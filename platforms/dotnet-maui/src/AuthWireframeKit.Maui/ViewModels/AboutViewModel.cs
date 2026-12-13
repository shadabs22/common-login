using AuthWireframeKit.Maui.Configuration;

namespace AuthWireframeKit.Maui.ViewModels;

public sealed class AboutViewModel(AuthKitOptions options) : ViewModelBase
{
    public string AppTitle => options.AppTitle;
    public string VersionText => $"Version {AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";
    public string KitVersionText => $"AuthWireframeKit.Maui {typeof(AboutViewModel).Assembly.GetName().Version?.ToString(3)}";
}
