using AuthWireframeKit.Maui.ViewModels;

namespace AuthWireframeKit.Maui.Views;

public partial class AboutPage : AuthPageBase
{
    public AboutPage(AboutViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
