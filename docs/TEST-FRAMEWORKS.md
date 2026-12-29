# Test framework selection

**Key fact:** Playwright's own test runner (`@playwright/test`, with fixtures, its HTML report and
sharding) exists **only for Node.js/TypeScript**. In .NET, Playwright is a *library*.
You pair it with a .NET test framework, and Microsoft ships ready-made base classes for three of them.

| | **NUnit** (chosen) | **MSTest** | **xUnit v3** | TUnit | Reqnroll (BDD) |
|---|---|---|---|---|---|
| Official Playwright package | ✅ `Microsoft.Playwright.NUnit` | ✅ `Microsoft.Playwright.MSTest` | ✅ `Microsoft.Playwright.Xunit` (+ community v3 support) | ❌ community only | ❌ runs on top of NUnit/MSTest/xUnit |
| Setup/teardown | `[SetUp]`/`[TearDown]` | `[TestInitialize]`/`[TestCleanup]` | constructor / `IAsyncLifetime` | `[Before]`/`[After]` | step bindings |
| Parameterised tests | `[TestCase]` ✔ rich | `[DataRow]` ✔ | `[Theory]`+`[InlineData]` ✔ | `[Arguments]` ✔ | Examples tables |
| Parallelism | per class or per test, opt-in | per class/method, opt-in | per class by default | parallel by default | inherits host |
| Order in Playwright's .NET docs | first | second | third | — | — |
| Maturity | 20+ years | 15+ years, Microsoft-owned | 15+ years | new (2024+) | SpecFlow's successor |

## Assessment

- **NUnit** (selected): first-class Playwright base classes, attribute-based lifecycle familiar from
  JUnit/TestNG, the widest set of examples, and fine-grained parallelism control.
- **MSTest**: a fine runner-up, especially in Microsoft-heavy shops. The modern v3+ is much better
  than its old reputation. Switching is mostly a find-and-replace of attributes.
- **xUnit**: widely used for unit tests. Constructor/`IDisposable` lifecycle and class fixtures
  make sharing browser state across tests more verbose.
- **TUnit**: promising, fast, source-generated. Too new and not officially supported by Playwright,
  which makes it a risk for a suite that must build predictably.
- **Reqnroll/BDD**: only worth it if non-developers write the scenarios. It adds a layer here.

All of them drive the same Playwright API, so page objects, locators and the API client would move
unchanged; only attributes and base classes differ.
