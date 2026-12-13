using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Validation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AuthWireframeKit.Maui.ViewModels;

public sealed partial class ForgotPasswordViewModel(IAuthService auth, IAuthNavigator navigator) : ViewModelBase
{
    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasConfirmation))]
    public partial string? ConfirmationMessage { get; set; }

    public bool HasConfirmation => !string.IsNullOrWhiteSpace(ConfirmationMessage);

    [RelayCommand]
    private Task SendResetLinkAsync() => RunBusyAsync(async () =>
    {
        ConfirmationMessage = null;
        var error = AuthValidator.ValidateForgotPassword(Email);
        if (error is not null)
        {
            ErrorMessage = error;
            return;
        }

        var result = await auth.ForgotPasswordAsync(new ForgotPasswordRequest(Email.Trim()));
        if (!result.Succeeded)
        {
            ErrorMessage = result.ErrorMessage ?? "Could not send the reset link.";
            return;
        }

        ConfirmationMessage = result.Message ?? "If an account exists for that email, a reset link is on its way.";
    });

    [RelayCommand]
    private Task BackToLoginAsync() => navigator.BackToLoginAsync();
}
