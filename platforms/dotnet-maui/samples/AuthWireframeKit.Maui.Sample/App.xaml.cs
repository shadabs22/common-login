using AuthWireframeKit.Maui.Abstractions;

namespace AuthWireframeKit.Maui.Sample;

public partial class App : Application
{
	private readonly IAuthNavigator _navigator;

	public App(IAuthNavigator navigator)
	{
		InitializeComponent();
		_navigator = navigator;
	}

	// Starts on the login flow (or the dashboard if a session already exists).
	protected override Window CreateWindow(IActivationState? activationState) =>
		new(_navigator.CreateRootPage());
}
