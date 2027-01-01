using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using Comfort.Common;
using EFT;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using RemoveTheDead;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using VersionChecker;

[assembly: TarkovVersion(48982)]

namespace RemoveTheDead
{
    [BepInPlugin("com.jbs4bmx.RemoveTheDead", "RTD", "5.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]

    public class RTDPlugin : BasePlugin
    {
        public static ConfigEntry<bool>? EnableClean { get; set; }
        public static ConfigEntry<bool>? EnableDebug { get; set; }
        public static ConfigEntry<int>? TimeToClean { get; set; }
        public static ConfigEntry<int>? DistToClean { get; set; }
        public static ConfigEntry<string>? RTDButton { get; set; } = null!;
        public static ConfigEntry<KeyboardShortcut>? RTDShortcut { get; set; }

        float Timer { get; set; }
        private bool isRemoving = false;

        internal static ManualLogSource? Logger { get; set; }

        public static RTDPlugin? Instance { get; private set; }

        internal static bool IsRaid(GameWorld gameWorld)
        {
            return gameWorld != null && (Comfort.Common.Singleton<IBotGame>.Instantiated
                || (gameWorld.TryCast<HideoutGameWorld>() == null && gameWorld.TryCast<NarrateGameWorld>() == null));
        }

        public override void Load()
        {
            Logger = Log;

            if (!TarkovVersion.CheckEftVersion(Logger, MetadataHelper.GetMetadata(this), Config))
            {
                return;
            }

            Instance = this;
            ClassInjector.RegisterTypeInIl2Cpp<RTDBehaviour>();
            AddComponent<RTDBehaviour>();

            const string sectionName = "Dead Body Removal Service";

            // Build UI and establish actionable parameters
            EnableDebug = Config.Bind(
                sectionName, "Enable Debug Logging", false,
                new ConfigDescription("Log verbose internal state (timer ticks, per-bot distance checks).", null,
                    new ConfigurationManagerAttributes { Order = 5 }));
            EnableClean = Config.Bind(
                sectionName, "Enable Auto Removal", true,
                new ConfigDescription("Enable Auto Removal?", null,
                    new ConfigurationManagerAttributes { Order = 4 }));
            TimeToClean = Config.Bind(
                sectionName, "Time to remove", 15,
                new ConfigDescription("Time (in minutes) to remove bodies.",
                    new AcceptableValueRange<int>(1, 60),
                    new ConfigurationManagerAttributes { Order = 3 }));
            DistToClean = Config.Bind(
                sectionName, "Distance to Clean", 30,
                new ConfigDescription("How far away should bodies be for cleanup.", null,
                    new ConfigurationManagerAttributes { Order = 2 }));
            RTDButton = Config.Bind(
                sectionName, "Remove The Dead", "Remove all dead bodies now",
                new ConfigDescription("Remove all dead bodies now", null,
                    new ConfigurationManagerAttributes { Order = 1, CustomDrawer = RTDButtonActionDrawer }));
            RTDShortcut = Config.Bind(
                sectionName, "Remove all dead bodies now", new KeyboardShortcut(KeyCode.F5),
                new ConfigDescription("The keyboard shortcut that runs the body removal service instantly.", null,
                    new ConfigurationManagerAttributes { Order = 0 }));

            Logger.Log(LogLevel.Info, $"[RTD] Config entries bound: EnableClean={EnableClean.Value}, TimeToClean={TimeToClean.Value}, DistToClean={DistToClean.Value}");
        }

        public void RTDButtonActionDrawer(ConfigEntryBase _entry)
        {
            bool button = GUILayout.Button("Remove The Dead", GUILayout.ExpandWidth(true));
            if (button)
            {
                if (RTDPlugin.EnableDebug!.Value) { Logger?.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by button press ==="); }
                RunRemovalNow();
            }
        }

        public void Update()
        {
            if (Ready() && RTDPlugin.EnableClean!.Value)
            {
                Timer += Time.deltaTime;
                if (Timer >= RTDPlugin.TimeToClean!.Value * 60f)
                {
                    if (RTDPlugin.EnableDebug!.Value) { Logger?.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by auto-removal service ==="); }
                    QueueRemoval().MoveNext();
                    Timer = 0f;
                    return;
                }
            }

            if (Input.GetKeyDown(RTDShortcut!.Value.MainKey))
            {
                if (RTDPlugin.EnableDebug!.Value) { Logger?.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by key press ==="); }
                RunRemovalNow();
                Timer = 0f;
                return;
            }
        }

        // Run dead bot removals on an interval as specified by the player.
        IEnumerator QueueRemoval()
        {
            if (isRemoving) yield break;
            isRemoving = true;
            int removedCount = 0;

            try
            {
                var bots = UnityEngine.Object.FindObjectsOfType<BotOwner>();
                var distThresholdSq = RTDPlugin.DistToClean!.Value * RTDPlugin.DistToClean!.Value;

                foreach (var bot in bots)
                {
                    if (bot?.HealthController == null || bot.Transform == null) continue;

                    var toPlayerSq = (Myplayer.Transform.position - bot.Transform.position).sqrMagnitude;
                    if (!bot.HealthController.IsAlive && toPlayerSq >= distThresholdSq)
                    {
                        try { RemoveBotAndWeapons(bot); removedCount++; }
                        catch (Exception ex) { Logger?.Log(LogLevel.Info, $"[RTD-ERROR] Failed to remove bot: {ex}"); }
                    }
                }

                if (RTDPlugin.EnableDebug!.Value) { Logger?.Log(LogLevel.Info, $"[RTD-DEBUG] Auto-removal complete. Removed {removedCount} bot(s)."); }
                isRemoving = false;
            }
            finally
            {
                isRemoving = false;
            }

            yield break;
        }

        // Manual removal (shortcut or button)
        public void RunRemovalNow()
        {
            int removedCount = 0;
            var bots = UnityEngine.Object.FindObjectsOfType<BotOwner>();
            var distThresholdSq = RTDPlugin.DistToClean!.Value * RTDPlugin.DistToClean!.Value;

            foreach (var bot in bots)
            {
                if (bot?.HealthController == null || bot.Transform == null) continue;

                var toPlayerSq = (Myplayer.Transform.position - bot.Transform.position).sqrMagnitude;
                if (!bot.HealthController.IsAlive && toPlayerSq >= distThresholdSq)
                {
                    try { RemoveBotAndWeapons(bot); removedCount++; }
                    catch (Exception ex) { Logger?.Log(LogLevel.Info, $"[RTD-ERROR] Failed to remove bot: {ex}"); }
                }
            }

            if (RTDPlugin.EnableDebug!.Value) { Logger?.Log(LogLevel.Info, $"[RTD-DEBUG] On-Demand removal complete. Removed {removedCount} bot(s)."); }
        }

        // Run removal of inactive bot weapons and then the inactive bots themselves
        private void RemoveBotAndWeapons(BotOwner bot)
        {
            Vector3 position = bot.Transform.position;

            if (RTDPlugin.EnableDebug!.Value)
            {
                Logger?.Log(LogLevel.Info,
                    $"[RTD-DEBUG] Removing bot '{bot}' at " +
                    $"({position.x:F1}, {position.y:F1}, {position.z:F1})");
            }

            UnityEngine.Object.Destroy(bot.gameObject);
            RemoveNearbyWeapons(position, 3.0f);
        }

        // Removes loose weapons around a specific position
        private void RemoveNearbyWeapons(Vector3 position, float radius)
        {
            float radiusSq = radius * radius;

            foreach (var lootItem in UnityEngine.Object.FindObjectsOfType<EFT.Interactive.LootItem>())
            {
                if (lootItem.Item is EFT.InventoryLogic.Weapon)
                {
                    float distSq = (position - lootItem.transform.position).sqrMagnitude;

                    if (distSq <= radiusSq)
                    {
                        if (RTDPlugin.EnableDebug!.Value)
                        {
                            Logger?.Log(LogLevel.Info,
                                $"[RTD-DEBUG] Removing bot weapon at " +
                                $"({lootItem.transform.position.x:F1}, {lootItem.transform.position.y:F1}, " +
                                $"{lootItem.transform.position.z:F1}) distSq={distSq:F2}");
                        }

                        UnityEngine.Object.Destroy(lootItem.gameObject);
                    }
                }
            }
        }

        public bool Ready() => Gameworld != null && Gameworld.AllAlivePlayersList != null && Gameworld.AllAlivePlayersList.Count > 0 && Myplayer is not HideoutPlayer;
        Player Myplayer => Gameworld.AllAlivePlayersList[0];
        GameWorld Gameworld => Singleton<GameWorld>.Instance;
    }

    public class RTDBehaviour : MonoBehaviour
    {
        public RTDBehaviour(IntPtr ptr) : base(ptr) { }

        private void Update()
        {
            RTDPlugin.Instance?.Update();
        }
    }
}
