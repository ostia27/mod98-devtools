using System;

using BepInEx;
using BepInEx.NET.Common;
using Microsoft.Xna.Framework.Input;
using Mod98;

namespace Mod98.DevTools;

/// <summary>
/// Debug hotkeys for a running round: currency, healing, weapon levels, clearing enemies, a state dump
/// and god mode.
/// </summary>
/// <remarks>
/// The keys are polled once per frame from <see cref="Events.FrameUpdate"/> and never consume or rewrite the
/// game's input, so the game keeps seeing every keystroke. Outside a round a press only writes a log line.
/// </remarks>
[BepInPlugin(Guid, PluginName, Version)]
[BepInDependency(Mod98Plugin.PluginGuid, "~0.10.0")]
public sealed class DevToolsPlugin : BasePlugin
{
    /// <summary>BepInEx GUID; dependent mods reference it in <c>[BepInDependency]</c>.</summary>
    public const string Guid = "mod98.devtools";

    /// <summary>Name BepInEx shows for the plugin.</summary>
    public const string PluginName = "Mod98 DevTools";

    /// <summary>Plugin version.</summary>
    public const string Version = "0.1.0";

    private KeyboardState previousKeyboard;

    private bool keyboardUnavailable;

    private bool frameReported;

    /// <summary>Subscribes the hotkey polling to the Mod98 frame event.</summary>
    public override void Load()
    {
        var actions = new DebugActions(Log);
        Api.Events.FrameUpdate += () => OnFrameUpdate(actions);

        Log.LogInfo($"Mod98 DevTools {Version} loaded; hotkeys work only while a round is running");
        Log.LogInfo("F1 +100 currency | F2 heal 100 | F3 level the first weapon | F4 kill all enemies | F5 log state | F6 god mode");
    }

    private void OnFrameUpdate(DebugActions actions)
    {
        KeyboardState current;
        try
        {
            current = Keyboard.GetState();
        }
        catch (Exception e)
        {
            if (!keyboardUnavailable)
            {
                keyboardUnavailable = true;
                Log.LogError($"F1-F6 disabled: the keyboard state is unavailable: {e.Message}");
            }

            return;
        }

        if (!frameReported)
        {
            frameReported = true;
            Log.LogInfo($"frame polling active (round running: {Api.IsRoundRunning})");
        }

        KeyboardState previous = previousKeyboard;
        previousKeyboard = current;

        if (Pressed(previous, current, Keys.F1))
            Run(actions, Keys.F1);
        if (Pressed(previous, current, Keys.F2))
            Run(actions, Keys.F2);
        if (Pressed(previous, current, Keys.F3))
            Run(actions, Keys.F3);
        if (Pressed(previous, current, Keys.F4))
            Run(actions, Keys.F4);
        if (Pressed(previous, current, Keys.F5))
            Run(actions, Keys.F5);
        if (Pressed(previous, current, Keys.F6))
            Run(actions, Keys.F6);
    }

    /// <summary>Edge detection: the key must be down now and up on the previous frame.</summary>
    private static bool Pressed(KeyboardState previous, KeyboardState current, Keys key) =>
        current.IsKeyDown(key) && !previous.IsKeyDown(key);

    private void Run(DebugActions actions, Keys key)
    {
        if (!Api.IsRoundRunning)
        {
            Log.LogInfo($"{key} ignored: no round is running");
            return;
        }

        try
        {
            switch (key)
            {
                case Keys.F1:
                    actions.AddCurrency();
                    break;
                case Keys.F2:
                    actions.Heal();
                    break;
                case Keys.F3:
                    actions.LevelFirstWeapon();
                    break;
                case Keys.F4:
                    actions.KillAllEnemies();
                    break;
                case Keys.F5:
                    actions.LogState();
                    break;
                case Keys.F6:
                    actions.ToggleGodMode();
                    break;
            }
        }
        catch (Exception e)
        {
            Log.LogError($"{key} failed: {e}");
        }
    }
}
