using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

/// <summary>
/// Base for every kit page: keeps content clear of notches, system bars and the soft keyboard, follows the style's background,
/// and forwards Appearing/Disappearing to the view model.
/// </summary>
public abstract class AuthPageBase : ContentPage
{
    protected AuthPageBase()
    {
        // All = notch/system bars + soft keyboard. On Android 15+ (forced edge-to-edge) this is what keeps
        // the keyboard from covering forms; the ScrollView then brings the focused field into view.
        SafeAreaEdges = new Microsoft.Maui.SafeAreaEdges(SafeAreaRegions.All);
        SetDynamicResource(StyleProperty, "AuthPageContainerStyle");
        SetDynamicResource(BackgroundColorProperty, "AuthScreenBackgroundColor");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as ViewModelBase)?.OnAppearing();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as ViewModelBase)?.OnDisappearing();
        base.OnDisappearing();
    }
}
