using AuthWireframeKit.Maui.Abstractions;
using AuthWireframeKit.Maui.Models;

namespace AuthWireframeKit.Maui.Configuration;

/// <summary>Everything a host app can configure through <c>builder.AddAuthWireframeKit(options => ...)</c>.</summary>
public sealed class AuthKitOptions
{
    private readonly List<DrawerMenuItem> _extraMenuItems = [];

    /// <summary>Style applied at start-up. Change it instead of renaming style files.</summary>
    public AuthStylePreset DefaultStyle { get; set; } = AuthStylePreset.StyleOne;

    /// <summary>Shows the style dropdown on Login, Register and Settings. Set to false for production.</summary>
    public bool ShowStyleSelector { get; set; } = true;

    /// <summary>Remembers the tester's style choice in <c>Preferences</c> across app restarts.</summary>
    public bool PersistStyleSelection { get; set; }

    /// <summary>Shows the "Fill Demo User" button and demo hints on the login page.</summary>
    public bool ShowDemoHelpers { get; set; } = true;

    public string DemoEmail { get; set; } = "demo@authkit.dev";
    public string DemoPassword { get; set; } = "Demo@123";

    public int MinPasswordLength { get; set; } = 6;

    /// <summary>Shows the optional "Add photo" picker on Register.</summary>
    public bool EnableProfileImage { get; set; } = true;

    /// <summary>Largest profile photo accepted after the picker has resized it. Default 2 MB.</summary>
    public long MaxProfileImageBytes { get; set; } = 2 * 1024 * 1024;

    /// <summary>The picker scales photos down so neither side exceeds this many pixels.</summary>
    public int ProfileImageMaxDimension { get; set; } = 512;

    /// <summary>Items per page in the dashboard explorer.</summary>
    public int DashboardPageSize { get; set; } = 6;

    public string AppTitle { get; set; } = "AuthWireframeKit";

    /// <summary>Drawer entries added by the host app, ordered by <see cref="DrawerMenuItem.Order"/> (default 850: between Settings and About).</summary>
    public IReadOnlyList<DrawerMenuItem> ExtraMenuItems => _extraMenuItems;

    internal Type AuthServiceType { get; private set; } = typeof(Services.DemoAuthService);
    internal Uri? RestApiBaseAddress { get; private set; }
    internal Type DashboardItemProviderType { get; private set; } = typeof(Services.DemoDashboardItemProvider);

    /// <summary>Endpoint paths used by <see cref="Services.RestAuthService"/>, relative to the base address.</summary>
    public RestAuthEndpoints RestEndpoints { get; } = new();

    /// <summary>Use your own <see cref="IAuthService"/> (registered as a singleton).</summary>
    public AuthKitOptions UseAuthService<TAuthService>() where TAuthService : class, IAuthService
    {
        AuthServiceType = typeof(TAuthService);
        RestApiBaseAddress = null;
        return this;
    }

    /// <summary>Use the built-in REST client that follows shared/contracts/auth-api.openapi.yaml.</summary>
    public AuthKitOptions UseRestAuthService(string baseAddress)
    {
        RestApiBaseAddress = new Uri(baseAddress.EndsWith('/') ? baseAddress : baseAddress + "/");
        AuthServiceType = typeof(Services.RestAuthService);
        return this;
    }

    /// <summary>Load dashboard items from your own source.</summary>
    public AuthKitOptions UseDashboardItemProvider<TProvider>() where TProvider : class, IDashboardItemProvider
    {
        DashboardItemProviderType = typeof(TProvider);
        return this;
    }

    /// <summary>Adds a drawer entry that opens <typeparamref name="TPage"/>. The page is registered in DI for you.</summary>
    public AuthKitOptions AddDrawerPage<TPage>(string title, string glyph = "▢", int order = 850) where TPage : Page
    {
        _extraMenuItems.Add(DrawerMenuItem.ForPage<TPage>(title, glyph, order));
        return this;
    }

    /// <summary>Adds a fully custom drawer entry.</summary>
    public AuthKitOptions AddDrawerItem(DrawerMenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _extraMenuItems.Add(item);
        return this;
    }
}

public sealed class RestAuthEndpoints
{
    public string Login { get; set; } = "auth/login";
    public string Register { get; set; } = "auth/register";
    public string ForgotPassword { get; set; } = "auth/forgot-password";
    public string Logout { get; set; } = "auth/logout";
}
