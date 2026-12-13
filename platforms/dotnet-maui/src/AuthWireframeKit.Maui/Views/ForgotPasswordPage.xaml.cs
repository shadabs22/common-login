using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

public partial class ForgotPasswordPage : AuthPageBase
{
    public ForgotPasswordPage(ForgotPasswordViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
