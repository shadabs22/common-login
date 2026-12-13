# AuthWireframeKit for Kotlin (Jetpack Compose)

**Status: planned.** Nothing has been built here yet.

| | |
|---|---|
| Kind | Mobile, native Android |
| Package | `auth-wireframe-kit-android` |

## When you start this platform

Follow [docs/adding-a-platform.md](../../docs/adding-a-platform.md). Planned layout:

```
kotlin-android/
├── README.md
├── settings.gradle.kts
├── auth-wireframe-kit/          library module (= src/): ui/screens, ui/theme/AuthTokens.kt, data/
└── sample/                      app module (= samples/)
```

Reference implementation: [platforms/dotnet-maui](../dotnet-maui/). Shared inputs: [design tokens](../../shared/design-tokens/), [API contract](../../shared/contracts/auth-api.openapi.yaml), [feature parity](../../shared/contracts/feature-parity.md).
