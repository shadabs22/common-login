namespace AuthWireframeKit.Maui.Services;

/// <summary>Keeps native system bars readable on the kit's light wireframe canvases.</summary>
internal static class SystemBars
{
    public static void Apply(ResourceDictionary style)
    {
#if ANDROID
        var window = Platform.CurrentActivity?.Window;
        if (window is null) return;

        // All three styles use light surfaces, so status/navigation bar icons must be dark.
        if (AndroidX.Core.View.WindowCompat.GetInsetsController(window, window.DecorView) is { } controller)
        {
            controller.AppearanceLightStatusBars = true;
            controller.AppearanceLightNavigationBars = true;
        }

        // Android 15+ draws edge-to-edge and ignores bar colors; older versions honor them.
        if (!OperatingSystem.IsAndroidVersionAtLeast(35)
            && style.TryGetValue("AuthCardSurfaceColor", out var value) && value is Color color)
        {
#pragma warning disable CA1422 // obsolete on API 35+, guarded above
            window.SetStatusBarColor(Microsoft.Maui.Platform.ColorExtensions.ToPlatform(color));
#pragma warning restore CA1422
        }
#endif
    }
}
