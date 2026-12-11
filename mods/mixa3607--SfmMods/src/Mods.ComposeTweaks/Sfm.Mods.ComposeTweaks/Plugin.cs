using ArcCreate;
using ArcCreate.Compose;
using ArcCreate.Compose.Popups;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace Sfm.Mods.ComposeTweaks;

/// <summary>
///     Applies configurable Compose editor quality-of-life tweaks and startup notifications for ArcCreate 1.2.68.
/// </summary>
[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public sealed class Plugin : BasePlugin
{
    internal static Plugin Instance { get; private set; } = null!;
    internal ManualLogSource Logger => Log;

    private Harmony? _harmony;
    private ConfigEntry<bool> _enabled = null!;
    private ConfigEntry<bool> _showStartupToast = null!;
    private ConfigEntry<string> _startupToastMessage = null!;
    private ConfigEntry<int> _targetFrameRateOverride = null!;

    /// <inheritdoc />
    public override void Load()
    {
        Instance = this;

        _enabled = Config.Bind("General", "Enabled", true,
            "Enable ArcCreate Compose tweaks.");
        _showStartupToast = Config.Bind("General", "ShowStartupToast", true,
            "Show an in-game ArcCreate notification when Compose finishes loading Gameplay.");
        _startupToastMessage = Config.Bind("General", "StartupToastMessage",
            "SFM ComposeTweaks active (ArcCreate 1.2.68)",
            "Text displayed in the Compose startup notification.");
        _targetFrameRateOverride = Config.Bind("Performance", "TargetFrameRateOverride", 0,
            "Override Application.targetFrameRate when > 0 (0 leaves ArcCreate's setting unchanged).");

        _targetFrameRateOverride.SettingChanged += (_, _) => ApplyFrameRateOverride();

        _harmony = new Harmony(PluginInfo.Guid);
        _harmony.PatchAll(typeof(ComposeManagerPatches));

        Log.LogInfo($"{PluginInfo.Name} {PluginInfo.Version} loaded; " +
                    $"enabled={_enabled.Value}, targetFpsOverride={_targetFrameRateOverride.Value}");
    }

    internal void OnComposeReady()
    {
        if (!_enabled.Value)
            return;

        ApplyFrameRateOverride();

        var locale = Settings.Locale?.Value ?? "<unset>";
        Log.LogInfo($"Compose ready (locale='{locale}', targetFrameRate={Application.targetFrameRate}).");

        if (_showStartupToast.Value && Services.Popups is not null)
        {
            Services.Popups.Notify(Severity.Info, _startupToastMessage.Value);
            Log.LogInfo($"Displayed startup toast: '{_startupToastMessage.Value}'.");
        }
    }

    private void ApplyFrameRateOverride()
    {
        if (!_enabled.Value)
            return;

        var fps = _targetFrameRateOverride.Value;
        if (fps > 0)
        {
            Application.targetFrameRate = fps;
            Log.LogInfo($"Applied TargetFrameRateOverride={fps}.");
        }
    }

    [HarmonyPatch(typeof(ComposeManager), nameof(ComposeManager.UseGameplay))]
    private static class ComposeManagerPatches
    {
        [HarmonyPostfix]
        private static void UseGameplayPostfix()
        {
            Instance.OnComposeReady();
        }
    }
}
