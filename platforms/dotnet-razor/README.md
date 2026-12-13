# AuthWireframeKit for ASP.NET Core Razor Pages

**Status: planned.** Nothing has been built here yet.

| | |
|---|---|
| Kind | Web, server-rendered |
| Package | `AuthWireframeKit.Razor` |

## When you start this platform

Follow [docs/adding-a-platform.md](../../docs/adding-a-platform.md). Planned layout:

```
dotnet-razor/
├── README.md
├── AuthWireframeKit.Razor.slnx
├── src/AuthWireframeKit.Razor/            Razor class library: Pages/Auth/*, wwwroot/css/auth-wireframe.css
└── samples/AuthWireframeKit.Razor.Sample/ ASP.NET Core host
```

Reference implementation: [platforms/dotnet-maui](../dotnet-maui/). Shared inputs: [design tokens](../../shared/design-tokens/), [API contract](../../shared/contracts/auth-api.openapi.yaml), [feature parity](../../shared/contracts/feature-parity.md).
