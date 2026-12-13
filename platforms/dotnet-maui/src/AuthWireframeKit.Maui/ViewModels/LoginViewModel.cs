using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Validation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AuthWireframeKit.Maui.ViewModels;

public sealed partial class LoginViewModel(
    IAuthService auth,
    ISessionService session,
    IStyleService styles,
    IAuthNavigator navigator,
    AuthKitOptions options) : StyleAwareViewModel(styles)
{
    [ObservableProperty]
    public partial string UserNameOrEmail { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PasswordToggleText))]
    public partial bool IsPasswordHidden { get; set; } = true;

    public string PasswordToggleText => IsPasswordHidden ? "Show" : "Hide";

    public bool ShowDemoHelpers => options.ShowDemoHelpers;

    public string DemoHint => $"Demo mode: no backend needed. Any valid email and a password of {options.MinPasswordLength}+ characters signs you in.";

    public string AppTitle => options.AppTitle;

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordHidden = !IsPasswordHidden;

    [RelayCommand]
    private void FillDemoUser()
    {
        UserNameOrEmail = options.DemoEmail;
        Password = options.DemoPassword;
        ErrorMessage = null;
    }

    [RelayCommand]
    private Task SignInAsync() => RunBusyAsync(async () =>
    {
        var error = AuthValidator.ValidateLogin(UserNameOrEmail, Password);
        if (error is not null)
        {
            ErrorMessage = error;
            return;
        }

        var result = await auth.LoginAsync(new LoginRequest(UserNameOrEmail.Trim(), Password));
        if (!result.Succeeded || result.Session is null)
        {
            ErrorMessage = result.ErrorMessage ?? "Sign in failed.";
            return;
        }

        session.Start(result.Session);
        Password = string.Empty;
        navigator.ShowDashboard();
    });

    [RelayCommand]
    private Task GoToRegisterAsync() => navigator.GoToRegisterAsync();

    [RelayCommand]
    private Task GoToForgotPasswordAsync() => navigator.GoToForgotPasswordAsync();
}
