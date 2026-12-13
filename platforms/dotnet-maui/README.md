# AuthWireframeKit for .NET MAUI

Wireframe-styled **login, register, forgot password and starter dashboard** for .NET MAUI (Android and iOS).
It runs without a backend (demo session), switches between three wireframe styles at runtime, and is built to be extended.

Status: **active, v0.1.0**. Target: .NET 10, `net10.0-android` / `net10.0-ios` (Mac Catalyst and Windows compile too).

## Quick start

```bash
cd platforms/dotnet-maui
dotnet build samples/AuthWireframeKit.Maui.Sample -f net10.0-android -t:Run     # Android emulator/device
dotnet build samples/AuthWireframeKit.Maui.Sample -f net10.0-ios -t:Run         # on a Mac
```

Or open `AuthWireframeKit.Maui.slnx` in Visual Studio and run **AuthWireframeKit.Maui.Sample**.
On the login screen, tap **Fill Demo User** → **Sign In**.

## Folder layout

```
dotnet-maui/
├── AuthWireframeKit.Maui.slnx
├── Directory.Build.props                 shared build settings (LangVersion, version, nullable)
├── src/AuthWireframeKit.Maui/            the kit (MAUI class library → NuGet "AuthWireframeKit.Maui")
│   ├── Abstractions/    IAuthService, ISessionService, IStyleService, IAuthNavigator, IDashboardItemProvider
│   ├── Models/          LoginRequest, RegisterRequest, ForgotPasswordRequest, AuthResult, UserSession,
│   │                    DashboardItem, DrawerMenuItem, AuthStylePreset, StyleOption
│   ├── Configuration/   AuthKitOptions
│   ├── Services/        DemoAuthService, RestAuthService, InMemorySessionService,
│   │                    WireframeStyleManager, AuthNavigator, DemoDashboardItemProvider
│   ├── ViewModels/      ViewModelBase, StyleAwareViewModel, Login/Register/ForgotPassword/Dashboard/Settings/About
│   ├── Views/           AuthPageBase, LoginPage, RegisterPage, ForgotPasswordPage,
│   │                    DashboardShell (drawer), DashboardPage, SettingsPage, AboutPage
│   ├── Controls/        StyleSelectorBar, PaginationBar, BorderlessEntry/Picker, AuthNavigationPage
│   ├── Styles/          StyleOne.xaml, StyleTwo.xaml, StyleThree.xaml   (generated, identical keys)
│   ├── Validation/      AuthValidator
│   └── Hosting/         builder.AddAuthWireframeKit(...)
├── samples/AuthWireframeKit.Maui.Sample/ host app: MauiProgram.cs, App.xaml.cs, Pages/ReportsPage (extra drawer page)
├── tests/ui-smoke/                       adb-driven end-to-end checks (auth, dashboard, style/session), see its README
└── tools/
    ├── generate_styles.py                regenerates Styles/*.xaml from shared/design-tokens
    ├── StyleTemplate.xaml.txt            template used by the generator
    └── Test-StyleKeys.ps1                fails if the three styles don't define the same keys
```

## Minimal setup in your own app

1. Reference the kit: `<ProjectReference Include="…/AuthWireframeKit.Maui.csproj" />` (or the NuGet package once published).
2. `MauiProgram.cs`:

```csharp
using AuthWireframeKit.Maui.Hosting;

builder.UseMauiApp<App>()
       .AddAuthWireframeKit();          // demo auth, StyleOne, style dropdown visible
```

3. `App.xaml.cs`:

```csharp
using AuthWireframeKit.Maui.Abstractions;

public partial class App(IAuthNavigator navigator) : Application
{
    protected override Window CreateWindow(IActivationState? state) => new(navigator.CreateRootPage());
}
```

(Call `InitializeComponent()` in a regular constructor if your `App` has XAML.) That's it: the app starts on Login, and goes to the Dashboard after Login or Register.

## How to…

### Make StyleTwo or StyleThree the default

```csharp
builder.AddAuthWireframeKit(o => o.DefaultStyle = AuthStylePreset.StyleTwo);
```

No files are renamed. With `o.PersistStyleSelection = true`, a style picked by the tester wins over the default on later launches. Stored under the `Preferences` key `AuthWireframeKit.SelectedStyle`.

You can also edit a style directly: change values in `shared/design-tokens/auth-wireframe-tokens.json`, then run `python tools/generate_styles.py`.

### Hide the style dropdown in production

```csharp
builder.AddAuthWireframeKit(o =>
{
#if DEBUG
    o.ShowStyleSelector = true;
#else
    o.ShowStyleSelector = false;
    o.ShowDemoHelpers  = false;   // also hide "Fill Demo User"
#endif
});
```

### Swap DemoAuthService for a real backend

**Option A: the built-in REST client.** Use it if your API follows [shared/contracts/auth-api.openapi.yaml](../../shared/contracts/auth-api.openapi.yaml):

```csharp
builder.AddAuthWireframeKit(o =>
{
    o.UseRestAuthService("https://api.example.com/");
    o.RestEndpoints.Login = "v1/auth/login";      // optional: change any path
});
```

**Option B: your own `HttpClient` implementation.**

```csharp
public sealed class MyAuthService(HttpClient http) : IAuthService
{
    public async Task<AuthResult> LoginAsync(LoginRequest r, CancellationToken ct = default)
    {
        var res = await http.PostAsJsonAsync("login", new { email = r.UserNameOrEmail, r.Password }, ct);
        if (!res.IsSuccessStatusCode) return AuthResult.Failure("Incorrect email or password.");
        var dto = await res.Content.ReadFromJsonAsync<MyLoginDto>(cancellationToken: ct);
        return AuthResult.Success(new UserSession { UserName = dto!.Name, Email = dto.Email, AccessToken = dto.Token });
    }
    public Task<AuthResult> RegisterAsync(RegisterRequest r, CancellationToken ct = default) => …;
    public Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest r, CancellationToken ct = default) => …;
    public Task SignOutAsync(CancellationToken ct = default) => Task.CompletedTask;
}

// MauiProgram.cs
builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri("https://api.example.com/") });
builder.AddAuthWireframeKit(o => o.UseAuthService<MyAuthService>());
```

The same pattern replaces the dashboard data (`o.UseDashboardItemProvider<MyItems>()`) and the session store: register your own `ISessionService` **before** `AddAuthWireframeKit`, for example one backed by `SecureStorage`.

### Add a page to the left drawer

```csharp
builder.AddAuthWireframeKit(o =>
{
    o.AddDrawerPage<ReportsPage>("Reports", "▤");              // default order 850: between Settings and About
    o.AddDrawerPage<InboxPage>("Inbox", "✉", order: 100);      // lower order = higher in the list
});
```

The page is registered in DI for you, so constructor injection works. Built-in order: Dashboard 0, Settings 800, About 900, Sign Out 1000. To make the page follow the active style, use the kit's keys with `DynamicResource` (see `samples/…/Pages/ReportsPage.xaml`):

```xml
<ContentPage BackgroundColor="{DynamicResource AuthScreenBackgroundColor}">
    <Border Style="{DynamicResource AuthCardStyle}" Stroke="{DynamicResource AuthBorderColor}"> … </Border>
</ContentPage>
```

## Options reference (`AuthKitOptions`)

| Option | Default | |
|---|---|---|
| `DefaultStyle` | `StyleOne` | Style at start-up |
| `ShowStyleSelector` | `true` | Style dropdown on Login, Register, Settings |
| `PersistStyleSelection` | `false` | Remember the chosen style in `Preferences` |
| `ShowDemoHelpers` | `true` | "Fill Demo User" button + demo hint |
| `DemoEmail` / `DemoPassword` | `demo@authkit.dev` / `Demo@123` | |
| `MinPasswordLength` | `6` | |
| `EnableProfileImage` | `true` | Optional "Add photo" on Register |
| `MaxProfileImageBytes` | `2 MB` | Largest photo accepted after resizing |
| `ProfileImageMaxDimension` | `512` | The picker scales photos down to this many pixels per side |
| `DashboardPageSize` | `6` | |
| `AppTitle` | `AuthWireframeKit` | Shown on Login and About |
| `UseAuthService<T>()`, `UseRestAuthService(url)`, `RestEndpoints` | demo | Auth backend |
| `UseDashboardItemProvider<T>()` | 24 demo items | Dashboard data |
| `AddDrawerPage<T>(title, glyph, order)`, `AddDrawerItem(item)` | — | Drawer extensions |

## Design decisions worth knowing

* **Root swap, not push.** `AuthNavigator` sets `Window.Page` to the `DashboardShell` after sign-in and back to the login `NavigationPage` after sign-out, so the Android Back button can't cross between them.
* **Every visual token is a `DynamicResource`** on the element itself (colors, borders, padding, sizes), not just a swapped `Style`. Android and iOS then update consistently when `WireframeStyleManager` replaces the dictionary in `Application.Current.Resources.MergedDictionaries`.
* **Picker re-entrancy guard.** `StyleAwareViewModel` sets `_isSyncingStyle` while it updates the Picker from `IStyleService.StyleChanged`, and `ApplyStyle` ignores the current style. A programmatic update therefore never loops back into `ApplyStyle`.
* **No `CollectionView` inside a `ScrollView`.** The dashboard is a `Grid` with rows `Auto,*,Auto`: greeting + header (view switch, top pagination), items (virtualized), bottom pagination. On wide, short screens (phone landscape) `DashboardPage` moves the greeting and the view switch to a left column, and the top pager to its own bar above the items on the right, so the items keep usable height.
* **Pagination** is `« First · ‹ Prev · Page X of Y · Next › · Last »`. First/Last are glyph-only (40dp) so the bar still fits a 360dp phone.
* **Profile photo.** Register uses `MediaPicker.PickPhotosAsync` (registered as `IMediaPicker`, so tests can swap it), and asks the picker to resize to `ProfileImageMaxDimension`. No permissions are needed: Android 13+ uses the system photo picker. `DemoAuthService` keeps a copy in the app cache and sets `AvatarUrl` to that path. `RestAuthService` sends it base64-encoded as `profileImage` (see the contract). The dashboard and drawer show it in place of the initials.
* **Grid/List** uses two `CollectionView`s that share `PagedItems` and toggle `IsVisible`. On iOS this is more reliable than swapping `ItemsLayout` at runtime, and the current page is kept.
* **Keyboard and safe area.** Forms sit in a `ScrollView`, and every kit page sets `SafeAreaEdges = All` (the .NET 10 replacement for `UseSafeArea`), which pads for notches, system bars **and the soft keyboard**. That padding is required on Android 15+, where `adjustResize` no longer resizes edge-to-edge apps. `WindowSoftInputModeAdjust.Resize` is still set for older Android versions.
* **System bars.** All three styles are light, so on Android the kit switches the status/navigation bar icons to dark. Give your host app neutral `colorPrimary`/`colorPrimaryDark` values (see the sample's `Platforms/Android/Resources/values/colors.xml`), or the template purple shows behind the status bar.
* MVVM uses CommunityToolkit.Mvvm 8.4.2 with `[ObservableProperty]` on C# 14 partial properties (`LangVersion` latest, no preview features needed).

## Feature parity

Tracks [shared/contracts/feature-parity.md](../../shared/contracts/feature-parity.md). All items are implemented in v0.1.0.
