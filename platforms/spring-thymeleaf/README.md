# AuthWireframeKit for Spring Boot + Thymeleaf

**Status: planned.** Nothing has been built here yet.

| | |
|---|---|
| Kind | Web, server-rendered (Spring MVC front end) |
| Package | `auth-wireframe-kit-spring-thymeleaf` |

## When you start this platform

Follow [docs/adding-a-platform.md](../../docs/adding-a-platform.md). Planned layout:

```
spring-thymeleaf/
├── README.md
├── settings.gradle.kts
├── auth-wireframe-kit/          library module (= src/): templates/auth/*.html, static/css, controllers
└── sample/                      Spring Boot host (= samples/)
```

Reference implementation: [platforms/dotnet-maui](../dotnet-maui/). Shared inputs: [design tokens](../../shared/design-tokens/), [API contract](../../shared/contracts/auth-api.openapi.yaml), [feature parity](../../shared/contracts/feature-parity.md).
