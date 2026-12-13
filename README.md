# Common Login: AuthWireframeKit

One login, register, forgot-password and starter dashboard design, built once per technology.
Each technology lives in its own folder under `platforms/`, and they all follow the same shared contract:
same screens, same behavior, same three wireframe styles, same REST API.

If you work in one technology, open its folder and start there. You don't need to look at the others.

## Platforms

| Folder | Technology | Kind | Status |
|---|---|---|---|
| [platforms/dotnet-maui](platforms/dotnet-maui/) | .NET MAUI (Android, iOS) | Mobile | **Active (v0.1)** |
| [platforms/dotnet-razor](platforms/dotnet-razor/) | ASP.NET Core Razor Pages | Web, server-rendered | Planned |
| [platforms/web-react](platforms/web-react/) | React + TypeScript | Web, SPA | Planned |
| [platforms/web-angular](platforms/web-angular/) | Angular | Web, SPA | Planned |
| [platforms/web-vanilla](platforms/web-vanilla/) | Plain HTML, CSS, JavaScript | Web, static | Planned |
| [platforms/spring-thymeleaf](platforms/spring-thymeleaf/) | Spring Boot MVC + Thymeleaf | Web, server-rendered | Planned |
| [platforms/kotlin-android](platforms/kotlin-android/) | Kotlin + Jetpack Compose | Mobile (Android) | Planned |

| Folder | Technology | Kind | Status |
|---|---|---|---|
| [backends/spring-boot-api](backends/spring-boot-api/) | Spring Boot REST API | Reference backend | Planned |
| [backends/aspnetcore-api](backends/aspnetcore-api/) | ASP.NET Core Minimal API | Reference backend | Planned |

## Repository layout

```
common-login/
├── README.md                     ← you are here
├── docs/
│   ├── architecture.md           ← what every platform kit must contain and how the parts fit
│   ├── naming-conventions.md     ← folder, package, namespace, token and file names per ecosystem
│   └── adding-a-platform.md      ← checklist for starting a new technology folder
├── shared/                       ← technology-neutral source of truth
│   ├── design-tokens/
│   │   └── auth-wireframe-tokens.json   ← StyleOne / StyleTwo / StyleThree values
│   └── contracts/
│       ├── auth-api.openapi.yaml        ← REST API every kit can call and every backend implements
│       └── feature-parity.md            ← screens, behavior and validation rules every kit implements
├── platforms/                    ← one folder per UI technology (front-end kits)
│   ├── dotnet-maui/              ← ACTIVE
│   └── …                         ← planned (README placeholders)
└── backends/                     ← optional reference implementations of the auth API
```

## Rules that keep the platforms consistent

1. **Shared first.** A change to screens, behavior, validation, tokens or the API starts in `shared/`, then gets applied to each platform.
2. **Same names everywhere.** Product name `AuthWireframeKit`, style names `StyleOne`/`StyleTwo`/`StyleThree`, and semantic token names (`AuthAccentColor` and so on) are the same in every technology, written in that ecosystem's casing. See [docs/naming-conventions.md](docs/naming-conventions.md).
3. **Self-contained platforms.** Each platform folder builds on its own with its own tooling. Nothing in `platforms/x` references `platforms/y`.
4. **Demo first.** Every kit runs with no backend (demo auth service, in-memory session) and can be switched to the shared REST API with one setting.

Start with [docs/architecture.md](docs/architecture.md).
