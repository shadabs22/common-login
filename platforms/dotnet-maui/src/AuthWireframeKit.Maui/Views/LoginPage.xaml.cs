using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

public partial class LoginPage : AuthPageBase
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        IdentifierEntry.Completed += (_, _) => PasswordEntry.Focus();
    }
}
