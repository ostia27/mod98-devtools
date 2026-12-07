# mod98-devtools

In-run debug hotkeys for *Desktop Survivors 98* using [Mod98](https://github.com/ostia27/mod98).

## Install

Requires Mod98 0.10.0 in `BepInEx\plugins`. Download `Mod98.DevTools.dll` from Releases or build it from source:

```powershell
dotnet build src\Mod98.DevTools -c Release
copy src\Mod98.DevTools\bin\Release\net6.0\Mod98.DevTools.dll "<game>\BepInEx\plugins\"
```

`GameDir` defaults to the standard Steam path; override it with `-p:GameDir=...` or `DS98_GAME_DIR`.

## Hotkeys

Keys are checked once per frame via `Api.Events.FrameUpdate` (edge-triggered, so holding a key only fires once). Each press logs the before/after values to `BepInEx\LogOutput.log`.

| Key | Action | Call |
| --- | --- | --- |
| F1 | +100 currency | `Api.AddCurrency(100)` |
| F2 | Heal 100 (clamped to max HP) | `Api.Heal(100)` |
| F3 | Level up first weapon | `Player.AcquiredWeapons[0].LevelUp()` |
| F4 | Kill all enemies | `EnemyManager.Instance.DestroyAllEnemies(canDropLoot: false)` |
| F5 | Log HP, currency, and weapons | `Api.TryGetState` + `Player.AcquiredWeapons` |
| F6 | Toggle god mode | `GameDebug.GodMode` |

## Notes

- Hotkeys only fire while `Api.IsRoundRunning` is true. Presses in menus or the lobby are ignored and logged.
- F3 targets `AcquiredWeapons[0]` and stops once it hits `Weapon.GetMaxLevel()`.
- F4 clears enemies without dropping loot. Bosses still run their normal death handler, which can finish the round.
- F6 toggles the game's built-in `GameDebug.GodMode` flag (checked inside `Player.TakeDamage`). Effects that bypass it via `GameManager.LoseHealth` or `ignoreDamageResistance` (such as "lose half HP" or instant-death chance events) still apply. God mode resets when you close the game.
