# mod98-devtools

Separate debug plugin for Mod98: six hotkeys that manipulate a running round through public game and Mod98 API
calls. It does not patch the game, does not add menus and does not touch Mod98 or the test mod.

## Build and install

Requires Desktop Survivors 98 with Mod98 0.10.0 in `BepInEx\plugins`.

```powershell
dotnet build src\Mod98.DevTools -c Release
copy src\Mod98.DevTools\bin\Release\net6.0\Mod98.DevTools.dll "<game>\BepInEx\plugins\"
```

`GameDir` defaults to the Steam path; override it with `-p:GameDir=...` or `DS98_GAME_DIR`.

## Hotkeys

Keys are polled once per frame from `Api.Events.FrameUpdate` with edge detection (a held key fires once), so the
plugin never consumes or blocks input: the game still receives every keystroke.

| Key | Action | Implementation |
| --- | --- | --- |
| F1 | +100 currency | `Api.AddCurrency(100)` |
| F2 | heal 100 | `Api.Heal(100)`, clamped by the game |
| F3 | first weapon +1 level | `Player.AcquiredWeapons[0].LevelUp()` |
| F4 | kill all enemies | `EnemyManager.Instance.DestroyAllEnemies(canDropLoot: false)` |
| F5 | log health, currency, weapons, levels | `Api.TryGetState` + `Player.AcquiredWeapons` |
| F6 | toggle god mode | `GameDebug.GodMode = !GameDebug.GodMode` |

Every press writes one line to `BepInEx\LogOutput.log`. The log line shows before and after values, so a hotkey
can be verified without looking at the screen.

## Limitations

- **Only inside a run.** When `Api.IsRoundRunning` is false (menus, lobby, between rounds) a press is logged as
  `F1 ignored: no round is running` and nothing is executed.
- **F3 is capped.** It always targets the first weapon in the list. If that weapon already reached
  `Weapon.GetMaxLevel()`, the press is logged as skipped instead of inventing a level past the cap.
- **F4 drops no loot.** Enemies are removed through the game's own `DestroyAllEnemies` path with loot disabled,
  the same cleanup the game runs at the end of a fight. Bosses still run their death handling, which can end the
  round.
- **F6 is the game's own flag.** `GameDebug.GodMode` is a public static bool consulted only by
  `Player.TakeDamage`. Damage that reaches health through `GameManager.LoseHealth` directly (some chance effects
  and max-health changes) and damage flagged `ignoreDamageResistance` (for example the "lose half HP" and "die"
  chance effects) still apply. There is no other public god-mode switch, so this is the only safe variant.
- **No UI, no config, no persistence.** Nothing is drawn and nothing survives a restart; god mode resets when the
  game process exits.
- **Game thread only.** All actions run from the game's update loop, which is the thread the game itself uses for
  these calls.

## Smoke test

1. Start the game and check `BepInEx\LogOutput.log` for `Mod98 DevTools 0.1.0 loaded` and the hotkey list.
2. Start a run and press each key once; each press adds one `F1`..`F6` line with the resulting values.
3. In a menu (no round), press a key once and confirm the `ignored: no round is running` line.
