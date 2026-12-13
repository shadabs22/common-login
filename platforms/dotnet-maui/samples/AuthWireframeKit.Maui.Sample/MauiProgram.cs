using AuthWireframeKit.Maui.Hosting;
using AuthWireframeKit.Maui.Models;
using AuthWireframeKit.Maui.Sample.Pages;
using Microsoft.Extensions.Logging;

namespace AuthWireframeKit.Maui.Sample;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.AddAuthWireframeKit(options =>
		{
			options.AppTitle = "AuthKit Sample";
			options.DefaultStyle = AuthStylePreset.StyleOne;   // or StyleTwo / StyleThree
			options.ShowStyleSelector = true;                  // set false for production builds
			options.PersistStyleSelection = true;              // remember the tester's choice

			// Real backend instead of the demo: options.UseRestAuthService("https://api.example.com/");
			// Your own implementation:            options.UseAuthService<MyAuthService>();

			// Extra drawer pages (registered in DI automatically).
			options.AddDrawerPage<ReportsPage>("Reports", "▤");
		});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
