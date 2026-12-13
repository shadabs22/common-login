using System.Diagnostics;
using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Styles;

namespace AuthWireframeKit.Maui.Services;

/// <summary>
/// Swaps the active wireframe style dictionary inside <c>Application.Current.Resources.MergedDictionaries</c>.
/// Pages reference every token with <c>DynamicResource</c>, so a swap updates all open screens at once.
/// </summary>
public sealed class WireframeStyleManager(AuthKitOptions options) : IStyleService
{
    internal const string PreferenceKey = "AuthWireframeKit.SelectedStyle";

    private ResourceDictionary? _appliedDictionary;
    private bool _initialized;

    public AuthStylePreset CurrentStyle { get; private set; } = options.DefaultStyle;

    public IReadOnlyList<StyleOption> AvailableStyles { get; } =
    [
        new(AuthStylePreset.StyleOne, "Style One", "Classic crisp wireframe"),
        new(AuthStylePreset.StyleTwo, "Style Two", "Soft card wireframe"),
        new(AuthStylePreset.StyleThree, "Style Three", "Compact high-contrast wireframe"),
    ];

    public bool ShowStyleSelector => options.ShowStyleSelector;

    public event EventHandler<AuthStylePreset>? StyleChanged;

    public void Initialize()
    {
        if (_initialized) return;

        var style = options.DefaultStyle;
        if (options.PersistStyleSelection
            && Enum.TryParse<AuthStylePreset>(Preferences.Default.Get(PreferenceKey, string.Empty), out var saved)
            && Enum.IsDefined(saved))
        {
            style = saved;
        }

        if (Swap(style)) _initialized = true;
    }

    public void ApplyStyle(AuthStylePreset style)
    {
        if (!_initialized)
        {
            CurrentStyle = style;
            Initialize();
            return;
        }

        if (style == CurrentStyle) return;
        if (!Swap(style)) return;

        if (options.PersistStyleSelection)
            Preferences.Default.Set(PreferenceKey, style.ToString());

        StyleChanged?.Invoke(this, style);
    }

    private bool Swap(AuthStylePreset style)
    {
        var app = Application.Current;
        if (app is null)
        {
            CurrentStyle = style;
            return false;
        }

        var merged = app.Resources.MergedDictionaries;

        // Remove what we applied before, plus any kit style a host merged statically (e.g. for XAML previews).
        foreach (var existing in merged.Where(IsKitStyle).ToList())
            merged.Remove(existing);

        _appliedDictionary = Create(style);
        merged.Add(_appliedDictionary);
        CurrentStyle = style;
        SystemBars.Apply(_appliedDictionary);
        WarnOnKeyMismatch(_appliedDictionary);
        return true;
    }

    private static bool IsKitStyle(ResourceDictionary dictionary) =>
        dictionary is StyleOne or StyleTwo or StyleThree;

    private static ResourceDictionary Create(AuthStylePreset style) => style switch
    {
        AuthStylePreset.StyleTwo => new StyleTwo(),
        AuthStylePreset.StyleThree => new StyleThree(),
        _ => new StyleOne(),
    };

    [Conditional("DEBUG")]
    private static void WarnOnKeyMismatch(ResourceDictionary applied)
    {
        if (applied is StyleOne) return;
        var reference = new StyleOne().Keys.ToHashSet();
        var missing = reference.Except(applied.Keys).ToList();
        if (missing.Count > 0)
            Debug.WriteLine($"[AuthWireframeKit] {applied.GetType().Name} is missing keys: {string.Join(", ", missing)}");
    }
}
