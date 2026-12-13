# Reference backends

Optional server implementations of [shared/contracts/auth-api.openapi.yaml](../shared/contracts/auth-api.openapi.yaml).
Any platform kit configured with its REST auth service (MAUI: `options.UseRestAuthService(url)`) can talk to any of them.
They are references, not production identity servers: put a real identity provider behind them for production.

| Folder | Package | Status |
|---|---|---|
| `spring-boot-api/` | `auth-wireframe-kit-api` (`com.commonlogin.authwireframekit.api`) | Planned |
| `aspnetcore-api/` | `AuthWireframeKit.Api` | Planned |
