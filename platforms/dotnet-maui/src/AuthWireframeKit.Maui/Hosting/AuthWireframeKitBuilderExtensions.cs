using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Configuration;
using AuthWireframeKit.Maui.Controls;
using AuthWireframeKit.Maui.Services;
using AuthWireframeKit.Maui.ViewModels;
using AuthWireframeKit.Maui.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Maui.Handlers;

namespace AuthWireframeKit.Maui.Hosting;

public static class AuthWireframeKitBuilderExtensions
{
    /// <summary>
    /// Registers the kit's services, view models and pages.
    /// Then, in <c>App.CreateWindow</c>: <c>return new Window(navigator.CreateRootPage());</c>
    /// </summary>
    public static MauiAppBuilder AddAuthWireframeKit(this MauiAppBuilder builder, Action<AuthKitOptions>? configure = null)
    {
        var options = new AuthKitOptions();
        configure?.Invoke(options);
        options.DashboardPageSize = Math.Max(1, options.DashboardPageSize);

        var services = builder.Services;
        services.AddSingleton(options);

        // Core services. Register your own IAuthService after this call, or use options.UseAuthService<T>().
        services.TryAddSingleton<ISessionService, InMemorySessionService>();
        services.TryAddSingleton<IStyleService, WireframeStyleManager>();
        services.TryAddSingleton<IAuthNavigator, AuthNavigator>();
        services.TryAddSingleton(MediaPicker.Default);
        services.TryAddSingleton(typeof(IDashboardItemProvider), options.DashboardItemProviderType);

        if (options.RestApiBaseAddress is { } baseAddress)
        {
            services.AddSingleton<IAuthService>(sp => new RestAuthService(
                new HttpClient { BaseAddress = baseAddress, Timeout = TimeSpan.FromSeconds(30) },
                sp.GetRequiredService<AuthKitOptions>(),
                sp.GetRequiredService<ISessionService>()));
        }
        else
        {
            services.AddSingleton(typeof(IAuthService), options.AuthServiceType);
        }

        // View models
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<ForgotPasswordViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<AboutViewModel>();

        // Pages
        services.AddTransient<LoginPage>();
        services.AddTransient<RegisterPage>();
        services.AddTransient<ForgotPasswordPage>();
        services.AddTransient<DashboardShell>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<AboutPage>();

        foreach (var item in options.ExtraMenuItems)
        {
            if (item.PageType is not null)
                services.TryAddTransient(item.PageType);
        }

        ConfigureBorderlessHandlers();
        return builder;
    }

    private static void ConfigureBorderlessHandlers()
    {
        EntryHandler.Mapper.AppendToMapping("AuthWireframeKit.Borderless", (handler, view) =>
        {
            if (view is not BorderlessEntry) return;
#if ANDROID
            handler.PlatformView.Background = null;
            handler.PlatformView.SetPadding(0, handler.PlatformView.PaddingTop, 0, handler.PlatformView.PaddingBottom);
#elif IOS || MACCATALYST
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });

        PickerHandler.Mapper.AppendToMapping("AuthWireframeKit.Borderless", (handler, view) =>
        {
            if (view is not BorderlessPicker) return;
#if ANDROID
            handler.PlatformView.Background = null;
            handler.PlatformView.SetPadding(0, handler.PlatformView.PaddingTop, 0, handler.PlatformView.PaddingBottom);
#elif IOS || MACCATALYST
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif WINDOWS
            handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
        });
    }
}
