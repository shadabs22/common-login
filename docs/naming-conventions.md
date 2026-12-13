# Naming conventions

The goal: someone who knows one platform can find the same thing in another platform by name.

## 1. Fixed vocabulary (identical concept in every platform)

| Concept | Canonical name | Notes |
|---|---|---|
| Product | `AuthWireframeKit` | Use the ecosystem's casing (see §3). |
| Styles | `StyleOne`, `StyleTwo`, `StyleThree` | Enum/union `AuthStylePreset`. Display names "Style One", … |
| Options object | `AuthKitOptions` | `defaultStyle`, `showStyleSelector`, `persistStyleSelection`, `showDemoHelpers`, `minPasswordLength`, `dashboardPageSize` |
| Services | `AuthService`, `SessionService`, `StyleService` | Interfaces prefixed `I` only where the ecosystem does that (.NET). |
| Built-in implementations | `DemoAuthService`, `RestAuthService`, `InMemorySessionService` | |
| DTOs | `LoginRequest`, `RegisterRequest`, `ForgotPasswordRequest`, `AuthResult`, `UserSession`, `DashboardItem`, `DrawerMenuItem` | Field names come from `shared/contracts/auth-api.openapi.yaml`. |
| Screens | `Login`, `Register`, `ForgotPassword`, `Dashboard`, `Settings`, `About` | Suffix by ecosystem: `LoginPage` (MAUI/Razor), `LoginScreen` (Compose), `LoginComponent` (Angular), `LoginPage.tsx` (React). |
| Screen state | `LoginViewModel`, `DashboardViewModel`, … | Use the ecosystem's term: ViewModel (MAUI, Compose), PageModel (Razor), hook `useLogin` (React), service/signal store (Angular). |

## 2. Folder names

* Platform folders: **`kebab-case`, `<ecosystem>-<framework>`** when the framework alone is ambiguous: `dotnet-maui`, `dotnet-razor`, `web-react`, `web-angular`, `web-vanilla`, `spring-thymeleaf`, `kotlin-android`.
* Backend folders: `<framework>-api`: `spring-boot-api`, `aspnetcore-api`.
* Inside every platform folder, the same top-level layout:

```
platforms/<platform-id>/
├── README.md        quick start, status, how to consume the kit
├── src/             the reusable kit (library/package/module)
├── samples/         a host app that uses the kit with minimal setup
├── tests/           unit/UI tests (optional at first)
└── tools/           platform-specific scripts (optional)
```

Where an ecosystem insists on its own layout (Gradle modules, Angular workspace), keep `README.md` at the top and map `src/` and `samples/` to the closest native equivalent: Gradle `:auth-wireframe-kit` and `:sample` modules, Angular `projects/auth-wireframe-kit` and `projects/sample`.

## 3. Package, project and namespace names

| Platform | Library / package | Sample | Namespace / package root |
|---|---|---|---|
| dotnet-maui | `AuthWireframeKit.Maui` (NuGet) | `AuthWireframeKit.Maui.Sample` | `AuthWireframeKit.Maui` |
| dotnet-razor | `AuthWireframeKit.Razor` (Razor class library, NuGet) | `AuthWireframeKit.Razor.Sample` | `AuthWireframeKit.Razor` |
| web-react | `@auth-wireframe-kit/react` (npm) | `sample` | — |
| web-angular | `@auth-wireframe-kit/angular` (npm) | `sample` | — |
| web-vanilla | `@auth-wireframe-kit/vanilla` (npm, plus a CDN-ready `dist/` folder) | `sample` | — |
| spring-thymeleaf | `auth-wireframe-kit-spring-thymeleaf` (Maven/Gradle artifact) | `auth-wireframe-kit-spring-thymeleaf-sample` | `com.commonlogin.authwireframekit.thymeleaf` |
| kotlin-android | `auth-wireframe-kit-android` (Gradle module / AAR) | `sample` | `com.commonlogin.authwireframekit.android` |
| backends/spring-boot-api | `auth-wireframe-kit-api` | — | `com.commonlogin.authwireframekit.api` |
| backends/aspnetcore-api | `AuthWireframeKit.Api` | — | `AuthWireframeKit.Api` |

Pattern: **product first, then technology** (`AuthWireframeKit.Maui`, not `Maui.AuthWireframeKit`). All packages then sort together in NuGet/npm/Maven, and the name reads "the AuthWireframeKit for MAUI". Replace the `com.commonlogin` group with your organization's reverse domain before publishing.

## 4. Design token names

Tokens are defined once in `shared/design-tokens/auth-wireframe-tokens.json` with **PascalCase semantic keys** prefixed `Auth`. Each platform keeps the meaning and changes only the casing:

| Token (canonical, used as-is in MAUI XAML) | CSS custom property (web, Razor, Thymeleaf) | Kotlin (Compose) |
|---|---|---|
| `AuthScreenBackgroundColor` | `--auth-screen-background-color` | `AuthTokens.screenBackgroundColor` |
| `AuthAccentColor` | `--auth-accent-color` | `AuthTokens.accentColor` |
| `AuthCardPadding` | `--auth-card-padding` | `AuthTokens.cardPadding` |
| `AuthPrimaryButtonStyle` | `.auth-primary-button` (CSS class) | `AuthPrimaryButton()` composable |

Rules:
* Name tokens by **role**, never by value (`AuthAccentColor`, not `Gray900`).
* All three styles define **every** token. Missing keys are a bug (MAUI: `tools/Test-StyleKeys.ps1`).
* Colors end in `Color`, sizes in `Size`/`Height`/`Thickness`/`Padding`/`Spacing`/`Radius`, composite styles in `Style`.
* Web style switching uses a root attribute: `<html data-auth-style="style-one">`. Style ids in data attributes and preferences are kebab-case: `style-one`, `style-two`, `style-three`.

## 5. File names

| Ecosystem | Files | Example |
|---|---|---|
| .NET | PascalCase, one type per file, file name = type name | `LoginViewModel.cs`, `LoginPage.xaml` |
| React | Components PascalCase, hooks/utilities camelCase | `LoginPage.tsx`, `useAuthStyle.ts` |
| Angular | Angular CLI kebab-case with type suffix | `login.page.ts`, `style.service.ts` |
| Vanilla JS | kebab-case | `login-page.js`, `style-switcher.js` |
| Java/Kotlin | PascalCase class files; Thymeleaf templates kebab-case | `LoginController.java`, `login.html`, `forgot-password.html` |
| Docs | kebab-case Markdown | `adding-a-platform.md` |

## 6. Shared storage keys

Use these keys wherever a platform persists something, so behavior can be compared across platforms:

| Purpose | Key |
|---|---|
| Selected style | `AuthWireframeKit.SelectedStyle` (value: `StyleOne` / `StyleTwo` / `StyleThree`) |
| Access token (only if a platform persists it, in secure storage) | `AuthWireframeKit.AccessToken` |
