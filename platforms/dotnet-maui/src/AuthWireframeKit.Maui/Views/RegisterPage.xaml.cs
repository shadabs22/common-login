using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

public partial class RegisterPage : AuthPageBase
{
    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        NameEntry.Completed += (_, _) => EmailEntry.Focus();
        EmailEntry.Completed += (_, _) => PasswordEntry.Focus();
        PasswordEntry.Completed += (_, _) => ConfirmEntry.Focus();
    }
}
