# AuthWireframeKit for plain HTML, CSS and JavaScript

**Status: planned.** Nothing has been built here yet.

| | |
|---|---|
| Kind | Web, static (no framework, no build step required) |
| Package | `@auth-wireframe-kit/vanilla` |

## When you start this platform

Follow [docs/adding-a-platform.md](../../docs/adding-a-platform.md). Planned layout:

```
web-vanilla/
├── README.md
├── src/                         auth-wireframe.css, js/ (ES modules), pages/*.html
├── dist/                        copy-paste/CDN bundle
└── samples/sample/              static demo site
```

Reference implementation: [platforms/dotnet-maui](../dotnet-maui/). Shared inputs: [design tokens](../../shared/design-tokens/), [API contract](../../shared/contracts/auth-api.openapi.yaml), [feature parity](../../shared/contracts/feature-parity.md).
