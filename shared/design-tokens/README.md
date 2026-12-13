# Design tokens

`auth-wireframe-tokens.json` is the single source of truth for the three wireframe styles.

* Keys are semantic (`AuthAccentColor`, `AuthCardPadding`), PascalCase, prefixed `Auth`, and **identical in every style**.
* Groups: `color`, `shape`, `spacing`, `typography`. Sizes are device-independent units (MAUI units, CSS `px`, Compose `dp`/`sp`).
* Thickness values are `{ "horizontal": n, "vertical": n }`.

## How each platform uses it

| Platform | How |
|---|---|
| dotnet-maui | `python platforms/dotnet-maui/tools/generate_styles.py` rewrites `Styles/StyleOne|Two|Three.xaml` |
| web-* / dotnet-razor / spring-thymeleaf (planned) | Generate one CSS file with `[data-auth-style="style-one"] { --auth-accent-color: … }` blocks |
| kotlin-android (planned) | Generate `AuthTokens.kt` with one `AuthStyleTokens` instance per style |

## Changing a value

1. Edit the JSON.
2. Run each active platform's generator.
3. Commit the JSON and the generated files together.

## Adding a token

Add it to **all three** styles in the JSON, use it in at least one platform, then follow the casing rules in [docs/naming-conventions.md](../../docs/naming-conventions.md#4-design-token-names).
