# Architecture

## The idea in one paragraph

`AuthWireframeKit` is a **starter kit, written separately for each technology**, with one shared design. Each platform kit is a reusable library plus a sample host app. A new project references the kit, runs it straight away on a demo session, picks one of three wireframe styles, points it at a backend when ready, and adds its own pages to the drawer. `shared/` holds everything that doesn't depend on a technology, so the platforms behave the same.

```
                 shared/  (source of truth, technology-neutral)
   ┌───────────────────────┬──────────────────────────┬─────────────────────┐
   │ design-tokens/*.json  │ contracts/auth-api.yaml  │ contracts/parity.md │
   └──────────┬────────────┴────────────┬─────────────┴──────────┬──────────┘
              │ mapped to native styles │ called by RestAuthService│ implemented by
              ▼                         ▼                          ▼
   platforms/dotnet-maui   platforms/web-react   platforms/…        backends/… (optional)
   (kit + sample)          (kit + sample)        (kit + sample)     (reference API)
```

## Layers every platform kit has

Names below are canonical. Each platform uses its own idiom, but every one of these parts exists.

| Layer | Contents | Swappable by host app? |
|---|---|---|
| **Contracts** | `AuthService`, `SessionService`, `StyleService`, (`AuthNavigator`, `DashboardItemProvider`) | Interfaces: yes |
| **Models (DTOs)** | `LoginRequest`, `RegisterRequest`, `ForgotPasswordRequest`, `AuthResult`, `UserSession`, `DashboardItem`, `DrawerMenuItem`, `AuthStylePreset`, `AuthKitOptions` | No: shared shape |
| **Default implementations** | `DemoAuthService` (no backend), `RestAuthService` (shared OpenAPI), `InMemorySessionService`, style manager | Yes |
| **Styles** | `StyleOne`, `StyleTwo`, `StyleThree`, all with the same semantic keys from `shared/design-tokens` | Values: yes. Keys: no |
| **Screens + state** | Login, Register, ForgotPassword, Dashboard (drawer + greeting + paged grid/list), Settings, About | Extend through the drawer API |
| **Composition** | One entry point: `builder.AddAuthWireframeKit(...)` (MAUI), `provideAuthWireframeKit(...)` (Angular), `<AuthKitProvider options>` (React), `@EnableAuthWireframeKit` / properties (Spring) | — |

## Behavior every kit must match

Full checklist: [shared/contracts/feature-parity.md](../shared/contracts/feature-parity.md). The main points:

* Start on Login. On success, **replace the navigation root** with the dashboard (Back never returns to Login). Sign Out clears the session and replaces the root with Login.
* A style dropdown at the top of Login and Register (and Settings), hidden by `showStyleSelector = false`. Switching updates every visible screen at once and stays in sync between screens.
* `defaultStyle` picks the start style without renaming files. `persistStyleSelection` remembers the choice.
* Dashboard: profile greeting, grid/list switch, top and bottom pagination bound to one state, 24 demo items, page size 6.

## Configuration surface (same option names everywhere)

| Option | Default | Purpose |
|---|---|---|
| `defaultStyle` | `StyleOne` | Style at start-up |
| `showStyleSelector` | `true` | Show the style dropdown (turn off in production) |
| `persistStyleSelection` | `false` | Remember the chosen style |
| `showDemoHelpers` | `true` | "Fill Demo User" button and demo hint |
| `minPasswordLength` | `6` | Client-side validation |
| `dashboardPageSize` | `6` | Explorer page size |
| auth service | demo | `useAuthService(custom)` or `useRestAuthService(baseUrl)` |
| drawer pages | Dashboard, Settings, About, Sign Out | `addDrawerPage(page, title, glyph)` |

## Versioning

* `shared/` is versioned by the repo. A breaking change to the API contract or token keys bumps the minor version of **every** active platform kit.
* Each platform publishes its own package with its own semver. Keep a short changelog in the platform README.
