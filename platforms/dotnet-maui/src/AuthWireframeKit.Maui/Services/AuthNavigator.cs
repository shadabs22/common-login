using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Views;
using Microsoft.Extensions.DependencyInjection;
using AndroidPlatform = Microsoft.Maui.Controls.PlatformConfiguration.Android;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using MauiApplication = Microsoft.Maui.Controls.Application;

namespace AuthWireframeKit.Maui.Services;

/// <summary>
/// Root-swapping navigation: signed-out pages live in one <see cref="NavigationPage"/>, the signed-in
/// area is a <see cref="DashboardShell"/>. Switching replaces <c>Window.Page</c>, so the Back button
/// never crosses between the two.
/// </summary>
public sealed class AuthNavigator(IServiceProvider services, IStyleService styles, ISessionService session) : IAuthNavigator
{
    public Page CreateRootPage()
    {
        styles.Initialize();

        // Pre-Android-15 keyboard handling. On Android 15+ (forced edge-to-edge) AuthPageBase's
        // SafeAreaEdges(All) is what keeps the keyboard off the form.
        MauiApplication.Current?.On<AndroidPlatform>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);

        return session.IsAuthenticated ? CreateDashboard() : CreateLoginFlow();
    }

    public void ShowLogin() => SetRoot(CreateLoginFlow());

    public void ShowDashboard() => SetRoot(CreateDashboard());

    public Task GoToRegisterAsync() => PushAsync<RegisterPage>();

    public Task GoToForgotPasswordAsync() => PushAsync<ForgotPasswordPage>();

    public Task BackToLoginAsync() =>
        CurrentWindow?.Page is NavigationPage nav ? nav.PopToRootAsync() : Task.CompletedTask;

    private static Window? CurrentWindow => MauiApplication.Current?.Windows.FirstOrDefault();

    private Page CreateLoginFlow() => new NavigationPage(services.GetRequiredService<LoginPage>());

    private Page CreateDashboard() => services.GetRequiredService<DashboardShell>();

    private Task PushAsync<TPage>() where TPage : Page
    {
        if (CurrentWindow?.Page is not NavigationPage nav) return Task.CompletedTask;
        if (nav.CurrentPage is TPage) return Task.CompletedTask; // ignore double taps
        return nav.PushAsync(services.GetRequiredService<TPage>());
    }

    private static void SetRoot(Page page)
    {
        var window = CurrentWindow;
        if (window is null) return;
        MainThread.BeginInvokeOnMainThread(() => window.Page = page);
    }
}
