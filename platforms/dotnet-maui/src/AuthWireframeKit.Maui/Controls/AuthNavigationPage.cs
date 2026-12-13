namespace AuthWireframeKit.Maui.Controls;

/// <summary>NavigationPage whose bar colors follow the active wireframe style.</summary>
public class AuthNavigationPage : NavigationPage
{
    public AuthNavigationPage(Page root) : base(root)
    {
        SetDynamicResource(BarBackgroundColorProperty, "AuthCardSurfaceColor");
        SetDynamicResource(BarTextColorProperty, "AuthPrimaryTextColor");
        SetDynamicResource(BackgroundColorProperty, "AuthScreenBackgroundColor");
    }
}
