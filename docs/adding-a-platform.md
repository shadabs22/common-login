# Adding a new platform

Use this checklist when you start a new technology folder (for example `platforms/web-react`).

1. **Folder and names.** Create `platforms/<platform-id>/` using the id and package names from [naming-conventions.md](naming-conventions.md). Replace the placeholder README.
2. **Layout.** `README.md`, `src/` (kit), `samples/` (host app), `tests/` (optional). The folder must build with its own tooling and must not reference other platform folders.
3. **Tokens.** Map every key of `shared/design-tokens/auth-wireframe-tokens.json` to native styles for all three styles. Add a check (script or test) that all three styles define the same keys.
4. **Contracts and models.** Implement the contracts and DTOs listed in [architecture.md](architecture.md). Use the field names from `shared/contracts/auth-api.openapi.yaml`.
5. **Default implementations.** `DemoAuthService` (same demo credentials: `demo@authkit.dev` / `Demo@123`), `RestAuthService`, an in-memory session, and the style manager.
6. **Screens.** Login, Register, ForgotPassword, Dashboard, Settings, About. Tick every item in [feature-parity.md](../shared/contracts/feature-parity.md).
7. **Composition entry point** with the option names from the architecture doc.
8. **Sample app** that starts on Login with minimal setup and shows one extra drawer page added by the host.
9. **README** for the platform: quick start, how to pick the default style, hide the style dropdown, switch to the REST API or a custom auth service, and add drawer pages. The MAUI README is the template.
10. Update the platform table in the root [README.md](../README.md) to **Active**.
