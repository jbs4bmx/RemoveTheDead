# Remove The Dead Change Log - v4.0.1

## Optimizations
  * [✅] Decrease strain on CPU during removal actions.
  * [✅] Increase efficiency of internal code related to bot search.
  * [✅] Increase efficiency of internal code related to bot weapon search.
  * [✅] Increase efficiency of bot/player radius calculation code.
  * [❌] Increase efficiency of bot/player distance calculation code. (Included in radius calculation code.)

## Restructuring
  * [✅] Reduce methods.
  * [✅] Cleanup code.
  * [✅] Remove unecessary duplicate code actions.
  * [✅] Combined code from `update()` functions into one uniform `update()` function.

## Additions
  * Added mod check logging to verify mod it active.
    - [✅] Entry can be found in `{SPTGameDir}\BepInEx\LogOutput.log` or `{SPTGameDir}\BepInEx\FullLogOutput.log`
  * Added debug logging.
    - [✅] Entries can be found in `C:\Users\{username}\AppData\LocalLow\Battlestate Games\EscapeFromTarkov\Player.log`
    - [🚧] Removed all unnecessary logging to keep log spam to a minimum.
  * Loot Handling
    - [🚧] Backpack drop option. Allow dropping of bot backpack with bot's loot items.
  * Statistics
    - [🚧] Log total count of bots removed from game for each scene (debugging).
    - [❌] Display running total of bots removed from game while in scene.

## Testing
  * Verified functionality in the following metrics.
    - [✅] BepInEx menu functions show up correctly.
    - [✅] Automated time-delayed bot removal service.
    - [✅] Enable/Disable feature for automated removal service.
    - [✅] Modification of timer amount displays and calculates correctly.
    - [✅] Shortcut key bot removal action.
    - [✅] BepInEx menu button bot removal action.
    - [✅] Enable/Disable feature for debugging log.
    - [✅] Verify existence of debugging log entries.

---

### Key:
  * [✅] = Task fully completed.
  * [❌] = Task canceled or not completed.
  * [🚧] = Task pending review or completion.
