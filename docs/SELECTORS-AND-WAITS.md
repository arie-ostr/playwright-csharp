# Selectors and waits

## Rule 1: locate elements the way a user perceives them

Order of preference, used throughout `tests/GiteaTests/Pages/`:

1. **Role + accessible name**: `GetByRole(AriaRole.Button, new() { Name = "Create Repository" })`
2. **Label**: `GetByLabel("Repository Name")`
3. **Visible text**: `GetByText("Private", new() { Exact = true })`
4. **Test id**: `GetByTestId(...)`. Gitea has none, which is common in real apps.
5. **CSS / attribute**: only for a *semantic* hook (`#issue-list`, `.issue-state-label`,
   `[data-signed-in-username]`), never for a *visual* one (`.ui.green.label`, `div > div:nth-child(3)`).
   Always with a comment saying why.

XPath is not used. The strategies below cover the cases where it might otherwise be tempting.

## Rule 2: selectors live ONLY in page objects

Tests never contain a selector string. A markup change in Gitea is fixed in one property of one
page class.

## The awkward ones, and the strategy used for each

| Element | Why it's awkward | Strategy | Where |
|---|---|---|---|
| User avatar menu | A picture with no text, no role, no label | Use the stable **data attribute** Gitea puts there for its own JS: `[data-signed-in-username]`. After opening it, select the item by role + name: `GetByRole(Menuitem, "Sign Out")` (see below). | `Pages/Components/NavBar.cs` |
| "Make repository private" checkbox | Fomantic-UI widget: the `<label>` is a sibling with no `for=`, so `GetByLabel` finds nothing | **Container + filter + role**: `.ui.checkbox` filtered by its text, then `GetByRole(Checkbox)` inside it | `Pages/NewRepositoryPage.cs` |
| Issue "Open"/"Closed" pill | Plain `div`, no role | Gitea's semantic class `.issue-state-label`, asserting on **text**, never colour | `Pages/IssuePage.cs` |
| Login error banner | No `role="alert"` | Semantic class `.flash-error` + exact text | `Pages/LoginPage.cs` |
| Two "Issues" links (global navbar + repo tab) | Same name, different meaning | **Scope first**: `GetByRole(Main).GetByRole(Link, "Issues")` | `Pages/RepositoryPage.cs` |

### Roles come from the live DOM, not the HTML source

The first version used `GetByRole(AriaRole.Link, "Sign Out")`, because the HTML source has
`<a href="/user/logout">`. The test timed out with the menu visibly open. The saved **trace**
(DOM snapshot) showed why: Gitea's JavaScript adds `role="menuitem"` to dropdown entries
after load, and an explicit role replaces the tag's natural "link" role. Fix: `AriaRole.Menuitem`.
Roles should be read from the live page (trace, devtools, `codegen`), not from server-rendered HTML.

General playbook when a selector looks ugly:

1. **Scope**: find a stable parent (landmark, id, list), then search inside it.
2. **Filter**: `.Filter(new() { HasText = "..." })` instead of positional `nth()`.
3. **Use the app's own data attributes** (`data-*`): they exist for code and change rarely.
4. **Request a test id**: adding `data-testid` to the application is usually a one-line change.
5. Run **codegen** (`./scripts/playwright.sh codegen http://localhost:3000`) to see the locator Playwright would choose.

## Rule 3: no manual waits

Count of `Thread.Sleep`, `Task.Delay` and `WaitForTimeoutAsync` in this repo: **0**.

- Actions auto-wait (visible, enabled, stable, not covered).
- Assertions on the page use `Expect(...)`, which retries until true (5 s, set in both `.runsettings` files).
- Navigation: page objects don't wait for "load". The next locator action waits for its element.
  The one exception is `LoginPage.LoginAsync`, which waits for the URL to leave `/user/login`. That is a
  *condition* (the login completed), so a test that navigates immediately afterwards cannot interrupt it.

The only "waiting" is at infrastructure level: Docker healthchecks make sure Postgres and Gitea
are up *before* tests start (`docker-compose.yml`). That is the appropriate layer for it.

### Why fixed sleeps are avoided

`Thread.Sleep(2000)` is too long on a fast machine (a slow suite) and too short on a busy CI
runner (a flaky suite), often both on the same day. Waiting for a *condition* is exactly as
long as needed.

## Locale pinning

Role and text selectors depend on the UI language. Gitea follows the browser's language, so
`UiTestBase` pins `Locale = "en-US"`. Otherwise a German Chrome would see "Anmelden",
not "Sign In".
