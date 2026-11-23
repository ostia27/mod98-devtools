using System;

using BepInEx;
using BepInEx.NET.Common;
using Microsoft.Xna.Framework.Input;
using Mod98;

namespace Mod98.DevTools;

[BepInPlugin(Guid, PluginName, Version)]
[BepInDependency(Mod98Plugin.PluginGuid, "~0.10.0")]
public sealed class DevToolsPlugin : BasePlugin
{
    public const string Guid = "mod98.devtools";

    public const string PluginName = "Mod98 DevTools";

    public const string Version = "0.1.0";

    private KeyboardState previousKeyboard;
    private bool keyboardUnavailable;
    private bool frameReported;
    private (Keys Key, Action Run)[] hotkeys = Array.Empty<(Keys, Action)>();

    public override void Load()
    {
        var actions = new DebugActions(Log);
        hotkeys = new (Keys, Action)[]
        {
            (Keys.F1, actions.AddCurrency),
            (Keys.F2, actions.Heal),
            (Keys.F3, actions.LevelFirstWeapon),
            (Keys.F4, actions.KillAllEnemies),
            (Keys.F5, actions.LogState),
            (Keys.F6, actions.ToggleGodMode),
        };

        Api.Events.FrameUpdate += OnFrameUpdate;

        Log.LogInfo($"Mod98 DevTools {Version} loaded; hotkeys work only while a round is running");
        Log.LogInfo("F1 +100 currency | F2 heal 100 | F3 level the first weapon | F4 kill all enemies | F5 log state | F6 god mode");
    }

    private void OnFrameUpdate()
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

        foreach ((Keys key, Action run) in hotkeys)
        {
            if (current.IsKeyDown(key) && !previous.IsKeyDown(key))
                Run(key, run);
        }
    }

    private void Run(Keys key, Action action)
    {
        if (!Api.IsRoundRunning)
        {
            Log.LogInfo($"{key} ignored: no round is running");
            return;
        }

        try
        {
            action();
        }
        catch (Exception e)
        {
            Log.LogError($"{key} failed: {e}");
        }
    }
}
