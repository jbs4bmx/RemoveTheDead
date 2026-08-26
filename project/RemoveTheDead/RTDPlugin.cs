using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using RemoveTheDead.Utilities;
using System.Collections;
using UnityEngine;
using static RemoveTheDead.Utilities.VersionChecker;

namespace RemoveTheDead
{
    [BepInPlugin("com.jbs4bmx.RemoveTheDead", "RTD", "4.1.3")]
    [BepInDependency("com.SPT.core", "4.1.3")]
    public class RTDPlugin : BaseUnityPlugin
    {
        public const int TarkovVersion = 40743;

        internal static ConfigEntry<bool>? EnableClean;
        internal static ConfigEntry<bool>? EnableDebug;
        internal static ConfigEntry<int>? TimeToClean;
        internal static ConfigEntry<int>? DistToClean;
        internal static ConfigEntry<string>? RTDButton { get; set; } = null!;
        internal static ConfigEntry<KeyboardShortcut>? RTDShortcut;

        float Timer { get; set; }
        private bool isRemoving = false;

        void Awake()
        {
            const string sectionName = "Dead Body Removal Service";

            // Verify EFT version is correct.
            if (!VersionChecker.CheckEftVersion(Logger, Info, Config))
            {
                throw new Exception("Invalid EFT Version");
            }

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
                if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by button press ==="); }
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
                    if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by auto-removal service ==="); }
                    StartCoroutine(QueueRemoval());
                    Timer = 0f;
                    return;
                }
            }

            if (Input.GetKeyDown(RTDShortcut!.Value.MainKey))
            {
                if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, "[RTD-DEBUG] === RTD action triggered by key press ==="); }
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
                var bots = FindObjectsOfType<BotOwner>();
                var distThresholdSq = RTDPlugin.DistToClean!.Value * RTDPlugin.DistToClean!.Value;

                foreach (var bot in bots)
                {
                    if (bot?.HealthController == null || bot.Transform == null) continue;

                    var toPlayerSq = (Myplayer.Transform.position - bot.Transform.position).sqrMagnitude;
                    if (!bot.HealthController.IsAlive && toPlayerSq >= distThresholdSq)
                    {
                        try { RemoveBotAndWeapons(bot); removedCount++; }
                        catch (Exception ex) { Logger.Log(LogLevel.Info, $"[RTD-ERROR] Failed to remove bot: {ex}"); }
                    }
                }

                if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, $"[RTD-DEBUG] Auto-removal complete. Removed {removedCount} bot(s)."); }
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
            var bots = FindObjectsOfType<BotOwner>();
            var distThresholdSq = RTDPlugin.DistToClean!.Value * RTDPlugin.DistToClean!.Value;

            foreach (var bot in bots)
            {
                if (bot?.HealthController == null || bot.Transform == null) continue;

                var toPlayerSq = (Myplayer.Transform.position - bot.Transform.position).sqrMagnitude;
                if (!bot.HealthController.IsAlive && toPlayerSq >= distThresholdSq)
                {
                    try { RemoveBotAndWeapons(bot); removedCount++; }
                    catch (Exception ex) { Logger.Log(LogLevel.Info, $"[RTD-ERROR] Failed to remove bot: {ex}"); }
                }
            }

            if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, $"[RTD-DEBUG] On-Demand removal complete. Removed {removedCount} bot(s)."); }
        }

        // Run removal of inactive bot weapons and then the inactive bots themselves
        private void RemoveBotAndWeapons(BotOwner bot)
        {
            if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, $"[RTD-DEBUG] Removing bot '{bot}' at {bot.Transform.position:F1}"); }

            // Detach & destroy the bot's GameObject
            Destroy(bot.gameObject);

            // Cleanup any loose weapons around the bot
            RemoveNearbyWeapons(bot.Transform.position, 3.0f);
        }

        // Removes loose weapons around a specific position
        private void RemoveNearbyWeapons(Vector3 position, float radius)
        {
            float radiusSq = radius * radius;

            foreach (var lootItem in FindObjectsOfType<EFT.Interactive.LootItem>())
            {
                if (lootItem.Item is EFT.InventoryLogic.Weapon)
                {
                    float distSq = (position - lootItem.transform.position).sqrMagnitude;
                    if (RTDPlugin.EnableDebug!.Value) { Logger.Log(LogLevel.Info, $"[RTD-DEBUG] Removing non-interactable bot weapon at {lootItem.transform.position:F1}  distSq={distSq:F2}"); }

                    if (distSq <= radiusSq) Destroy(lootItem.gameObject);
                }
            }
        }

        public bool Ready() => Gameworld != null && Gameworld.AllAlivePlayersList != null && Gameworld.AllAlivePlayersList.Count > 0 && Myplayer is not HideoutPlayer;
        Player Myplayer => Gameworld.AllAlivePlayersList[0];
        GameWorld Gameworld => Singleton<GameWorld>.Instance;
    }
}
