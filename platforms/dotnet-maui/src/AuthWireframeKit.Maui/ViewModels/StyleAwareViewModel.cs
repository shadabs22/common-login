using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AuthWireframeKit.Maui.ViewModels;

/// <summary>
/// Shared logic for pages with the top style dropdown (Login, Register, Settings).
/// All of them read and write the single <see cref="IStyleService"/>, so a change on one page
/// shows on the others. <c>_isSyncingStyle</c> stops a programmatic update of the Picker from
/// calling <see cref="IStyleService.ApplyStyle"/> again (no re-entrant loops).
/// </summary>
public abstract partial class StyleAwareViewModel : ViewModelBase
{
    private readonly IStyleService _styles;
    private bool _isSyncingStyle;
    private bool _isSubscribed;

    protected StyleAwareViewModel(IStyleService styles)
    {
        _styles = styles;
        SyncSelectedStyle(styles.CurrentStyle);
    }

    public IReadOnlyList<StyleOption> AvailableStyles => _styles.AvailableStyles;

    public bool ShowStyleSelector => _styles.ShowStyleSelector;

    [ObservableProperty]
    public partial StyleOption? SelectedStyle { get; set; }

    partial void OnSelectedStyleChanged(StyleOption? value)
    {
        if (_isSyncingStyle || value is null) return;
        _styles.ApplyStyle(value.Preset);
    }

    public override void OnAppearing()
    {
        base.OnAppearing();
        if (!_isSubscribed)
        {
            _styles.StyleChanged += OnStyleChanged;
            _isSubscribed = true;
        }
        // Another page may have changed the style while this one was hidden.
        SyncSelectedStyle(_styles.CurrentStyle);
    }

    public override void OnDisappearing()
    {
        base.OnDisappearing();
        if (_isSubscribed)
        {
            _styles.StyleChanged -= OnStyleChanged;
            _isSubscribed = false;
        }
    }

    private void OnStyleChanged(object? sender, AuthStylePreset preset) => SyncSelectedStyle(preset);

    private void SyncSelectedStyle(AuthStylePreset preset)
    {
        var option = AvailableStyles.FirstOrDefault(o => o.Preset == preset);
        if (Equals(SelectedStyle, option)) return;

        _isSyncingStyle = true;
        try
        {
            SelectedStyle = option;
        }
        finally
        {
            _isSyncingStyle = false;
        }
    }
}
