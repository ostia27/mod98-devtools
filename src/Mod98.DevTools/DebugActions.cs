using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using BepInEx.Logging;
using DesktopSurvivors.Behaviors.Player;
using DesktopSurvivors.Behaviors.Weapons;
using DesktopSurvivors.Core;
using DesktopSurvivors.Managers;
using Mod98;

namespace Mod98.DevTools;

/// <summary>Actions behind the F1-F6 hotkeys. Each one assumes a round is already running.</summary>
internal sealed class DebugActions
{
    private const int CurrencyPerPress = 100;
    private const float HealPerPress = 100f;

    private readonly ManualLogSource log;

    internal DebugActions(ManualLogSource log) => this.log = log;

    /// <summary>F1: adds <see cref="CurrencyPerPress"/> through <c>GameManager.AddCurrency</c>.</summary>
    internal void AddCurrency()
    {
        int before = Api.Currency;
        Api.AddCurrency(CurrencyPerPress);
        log.LogInfo($"F1: currency {before} -> {Api.Currency} (+{CurrencyPerPress})");
    }

    /// <summary>F2: heals through <c>GameManager.AddHealth</c>, so the game clamps at the maximum.</summary>
    internal void Heal()
    {
        float before = Api.Health;
        float maxBefore = Api.MaxHealth;
        Api.Heal(HealPerPress);
        log.LogInfo(
            $"F2: health {Format(before)}/{Format(maxBefore)} -> {Format(Api.Health)}/{Format(Api.MaxHealth)}");
    }

    /// <summary>F3: calls the public <c>Weapon.LevelUp</c> on the player's first weapon.</summary>
    internal void LevelFirstWeapon()
    {
        if (!Api.TryGetPlayer(out Player? player))
        {
            log.LogWarning("F3: skipped, the game has no player yet");
            return;
        }

        List<Weapon>? weapons = player.AcquiredWeapons;
        if (weapons is null || weapons.Count == 0)
        {
            log.LogInfo("F3: skipped, the player has no weapons");
            return;
        }

        Weapon? weapon = null;
        foreach (Weapon? candidate in weapons)
        {
            if (candidate is null)
                continue;

            weapon = candidate;
            break;
        }

        if (weapon is null)
        {
            log.LogInfo("F3: skipped, the weapon list holds no instance");
            return;
        }

        int maxLevel = weapon.GetMaxLevel();
        if (weapon.Level >= maxLevel)
        {
            log.LogInfo($"F3: skipped, '{weapon.Title}' is already at max level {maxLevel}");
            return;
        }

        int before = weapon.Level;
        weapon.LevelUp();
        log.LogInfo($"F3: '{weapon.Title}' level {before} -> {weapon.Level} (max {weapon.GetMaxLevel()})");
    }

    /// <summary>
    /// F4: clears the room through <c>EnemyManager.DestroyAllEnemies</c>; loot is off, matching the game's
    /// own end-of-fight cleanup.
    /// </summary>
    internal void KillAllEnemies()
    {
        EnemyManager manager = EnemyManager.Instance;

        int count = manager.GetAllEnemiesSnapshot().Count;
        if (count == 0)
        {
            log.LogInfo("F4: skipped, no enemies are registered");
            return;
        }

        manager.DestroyAllEnemies(canDropLoot: false);
        log.LogInfo($"F4: killed {count} enemies (loot disabled)");
    }

    /// <summary>F5: one line with health, currency, weapons and their levels.</summary>
    internal void LogState()
    {
        if (!Api.TryGetState(out GameState state))
        {
            log.LogWarning("F5: skipped, the game state could not be read");
            return;
        }

        var text = new StringBuilder("F5: ");
        text.Append(state.RoundRunning ? "round running" : "round stopped");
        text.Append(", hp ").Append(Format(state.Health)).Append('/').Append(Format(state.MaxHealth));
        text.Append(", currency ").Append(state.Currency.ToString(CultureInfo.InvariantCulture));

        Player? player = state.Player;
        if (player is null)
        {
            text.Append(", player none");
            log.LogInfo(text.ToString());
            return;
        }

        AppendWeapons(text, player.AcquiredWeapons);
        text.Append(", passives ").Append(player.AcquiredPassives?.Count ?? 0);

        log.LogInfo(text.ToString());
    }

    /// <summary>F6: flips the game's own public god flag that <c>Player.TakeDamage</c> consults.</summary>
    internal void ToggleGodMode()
    {
        bool enabled = !GameDebug.GodMode;
        GameDebug.GodMode = enabled;

        log.LogInfo(enabled
            ? "F6: god mode on; damage routed through Player.TakeDamage is ignored, chance effects that bypass it still hurt"
            : "F6: god mode off; the player takes damage again");
    }

    private static void AppendWeapons(StringBuilder text, List<Weapon>? weapons)
    {
        if (weapons is null || weapons.Count == 0)
        {
            text.Append(", weapons none");
            return;
        }

        text.Append(", weapons ").Append(weapons.Count).Append(" [");
        bool first = true;
        foreach (Weapon? weapon in weapons)
        {
            if (weapon is null)
                continue;

            if (!first)
                text.Append("; ");
            first = false;

            text.Append(weapon.Title)
                .Append(" lvl ")
                .Append(weapon.Level)
                .Append('/')
                .Append(weapon.GetMaxLevel());
        }

        text.Append(']');
    }

    private static string Format(float value) => value.ToString("0.#", CultureInfo.InvariantCulture);
}
