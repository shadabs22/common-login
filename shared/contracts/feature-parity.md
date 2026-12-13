# Feature parity checklist

Every platform kit implements all of this. Copy the list into the platform README and tick it off.

## Style switching
- [ ] Three styles, `StyleOne` (default), `StyleTwo`, `StyleThree`, built from `shared/design-tokens`.
- [ ] Style dropdown at the **top** of Login and Register (also on Settings), labelled "Style One / Style Two / Style Three".
- [ ] Changing it applies right away to every visible screen. Login, Register and Settings stay in sync.
- [ ] Setting the selection in code never triggers another apply (no re-entrant loop).
- [ ] `defaultStyle`, `showStyleSelector`, `persistStyleSelection` options.

## Login
- [ ] Email/username field (email keyboard), password field with Show/Hide.
- [ ] Sign In button with a busy indicator; disabled while busy.
- [ ] Inline error message area.
- [ ] "Fill Demo User" button when `showDemoHelpers` (fills `demo@authkit.dev` / `Demo@123`).
- [ ] Links to Register and Forgot Password.

## Register
- [ ] Optional profile photo at the top of the form: preview box (shows "＋" when empty), "Add photo" / "Change photo", and "Remove". JPG, PNG or WebP; resized to 512 px max; up to 2 MB (`enableProfileImage`, `maxProfileImageBytes`). Cancelling the picker keeps the current photo.
- [ ] Name/username, email, password, confirm password.
- [ ] Validation (in this order): name required → email required → email format → password required → min length (`minPasswordLength`, default 6) → passwords match.
- [ ] Create Account with busy state; link back to Login.

## Forgot password
- [ ] Email field with format validation; Send Reset Link button with busy state.
- [ ] **Neutral** confirmation banner (never reveals whether the account exists); link back to Login.

## Session and navigation
- [ ] On login/register success: store `UserSession` (userName, email, avatarUrl, isDemoSession, tokens) and **replace the navigation root** with the dashboard. Back must not return to Login.
- [ ] Sign Out (drawer) clears the session and replaces the root with Login.

## Dashboard
- [ ] Left drawer: header with username, email and a session badge ("TEMPORARY DEMO SESSION" / "SIGNED IN").
- [ ] Drawer entries: Dashboard, Settings, About, Sign Out, plus host-registered pages (`addDrawerPage`).
- [ ] Section 1: avatar (the profile photo when `avatarUrl` is set, otherwise initials) + "Hello, {userName}" + session status line. The drawer header uses the same avatar.
- [ ] Section 2: Grid/List switch, top pagination (« First · ‹ Prev · Page X of Y · Next › · Last »), items, bottom pagination; both bars share one state. First/Prev are disabled on page 1, Next/Last on the last page.
- [ ] Grid: 2 columns on phones, more on wider screens. List: one card per row. Switching keeps the current page.
- [ ] 24 demo items, page size 6 (`dashboardPageSize`).
- [ ] No nested scroll containers: the item list is the only scrolling region.

## Validation messages (exact text, for consistent QA across platforms)

| Rule | Message |
|---|---|
| Login identifier empty | Enter your email or username. |
| Identifier has `@` but isn't a valid email | Enter a valid email address. |
| Password empty | Enter your password. |
| Register name empty | Enter your name or username. |
| Email empty | Enter your email address. |
| Email invalid | Enter a valid email address. |
| Register password empty | Enter a password. |
| Password too short | Password must be at least {n} characters. |
| Passwords differ | Passwords do not match. |
| Photo is not JPG/PNG/WebP | Choose a JPG, PNG or WebP image. |
| Photo is too large | Profile photo must be {n} MB or smaller. |
| Photo can't be read | That image could not be read. Choose another one. |
