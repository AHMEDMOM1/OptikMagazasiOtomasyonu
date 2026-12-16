# Project Review

Date: December 16, 2026. Baseline commit: `f9a7243`.

## Result

- Built the application and launched its main window on Windows.
- All 17 tests passed locally using .NET SDK 8.0.428 and runtime 8.0.34.
- The NuGet audit reported no known vulnerable packages after updates, including transitive dependencies.
- Added setup documentation and replaced the previous CI verifier with a build and test run of the actual solution.

## Fixed findings

| Finding | Change |
| --- | --- |
| Duplicate definitions of `IFiyatHesaplanabilir` and `SatisKalemi` | Kept the standalone definitions and removed duplicates. |
| Missing `HttpClient` import | Added the required namespace. |
| Strings assigned to integer frame measurements | Corrected seed and product-form measurements. |
| Unsupported DevExpress API members | Corrected layout group creation, application-button settings and alignment. |
| Prescription buttons never attached to the form | Added the buttons to the input container. |
| Charts overlap or shrink to unusable sizes | Defined layout rows and columns and removed inappropriate size constraints. |
| Cart preview differs from the saved sale amount | Used the same tax-inclusive pricing and high-index lens discount cap for preview and persistence. |
| Failed sales leave stock mutations in EF's tracker | Restored stock and modification flags and detached failed sale records before rethrowing. |
| Sales can overwrite stock changed by another connection | Added a stock concurrency token and a regression test. |
| A sale can reference another customer's prescription | Validated customer existence and prescription ownership. |
| Incomplete cart validation | Rejected nonpositive quantities and discounts outside 0–100 before stock changes. |
| Prescription relationship does not use the declared navigation | Configured the navigation explicitly, avoiding an unintended additional relationship. |
| Sample data can be partially committed | Wrapped seeding in a transaction. |
| Revenue aggregation depends on SQLite decimal support | Aggregated decimal values in C# after filtering. |
| Missing-key sentinel strings are sent as credentials | Returned empty values and skipped unconfigured providers. |
| Empty AI responses prevent fallback | Continued to Gemini or local advice for empty or malformed responses. |
| HTTP resources are not consistently disposed | Disposed response bodies, responses and owned clients. |
| Example settings do not match the configuration reader | Matched the JSON structure and documented `appsettings.local.json`. |
| Invalid numeric input silently becomes zero | Rejected invalid price and stock input. |
| Deleting a customer with sales leaves a rejected deletion tracked | Blocked the operation before marking the customer deleted. |
| Old SQLite and cryptography dependencies have security advisories | Updated EF Core, SQLite and cryptography packages, then reran the NuGet audit. |
| CI compiles copied source fragments instead of application forms | Built the complete solution and added reproducible tests. |

The first build produced five error diagnostics. Removing duplicate types exposed seven additional diagnostics. All were fixed.

## Validation

The 17 passing test cases cover:

1. SQLite schema creation, seeded relationships and idempotent initialization.
2. Successful sales with tax, discount and stock deductions.
3. Failed multi-line sales followed by a retry on the same context.
4. Four invalid quantity or discount cases.
5. Missing customers, another customer's prescription and empty carts.
6. Preventing deletion of sold products and creating, updating and deleting new products.
7. Rejecting stale stock and ensuring failed sale data cannot leak into a subsequent save.
8. Product-specific tax rates and high-index lens discount limits.
9. Five AI cases: no configuration, primary success, malformed response, empty response and network failure, all using mock HTTP.
10. Creating and showing the customer, prescription, inventory, checkout, reporting and assistant forms on an STA thread; checking prescription buttons, chart bounds and cart/persisted amount agreement.

A separate executable launch initially opened the original dashboard and created a database in an isolated temporary working directory. Windows UI Automation confirmed dashboard labels and navigation buttons before the process was closed.

## OPTIKA interface review

The subsequent redesign uses `4c6be13` as its baseline. It adds an original optical SVG mark, a multi-resolution Windows icon, a green/gold palette, the DevExpress WXI skin, an overview dashboard and shared styling for all six operation screens. Interface labels, validation messages and assistant advice are in English; legacy payment, category and face-shape values are mapped for display without a schema migration.

- Release tests now pass all **18** cases, including actual dashboard button clicks that open and close every modal workspace, then refresh the overview.
- Stronger layout assertions check useful report-chart dimensions and assistant response height. These checks prevent the compact charts and response area discovered during visual review.
- Money formatting is explicitly Turkish lira across the overview, inventory, checkout, reports and assistant store summary. A regression check under an `en-AE` regional culture prevents the system currency from incorrectly appearing as AED.
- The self-contained Windows demo was launched from `C:\Users\kat20\OptikDemo`; navigation to all six workspaces was exercised and screenshots captured without changing its existing records.
- Offline advice recognizes both English and stored Turkish face-shape values, including long/rectangular faces. Mock HTTP checks confirm that online prompts request English responses. Live providers were not called.
- The earlier synchronous UI Automation invocation timed out while opening a modal window. Asynchronous window-message clicks opened the Customers workspace successfully; no application navigation fix was needed for that timeout.

See [DEMO_GUIDE.md](DEMO_GUIDE.md) for launch instructions and preview images.

## Remaining limitations

- DevExpress evaluation warnings `DX1000` and `DX1001` remain. They concern licensing and were not disabled or hidden.
- Live AI provider calls were not exercised. Protocol handling and fallback behavior were tested with mock responses; live access requires valid configuration.
- Tests use isolated SQLite databases. No migration of an existing user database was performed. Older schemas may retain an unused implicit relationship column.
- Database monetary columns retain the original `double` conversion. Application calculations use `decimal`; moving storage to integer minor units requires a separate data migration.
- The database path remains relative to the working directory. Launch consistently from the same directory to reuse the same data.

## Local exploration graph

A graph of the original source baseline was generated in the Git-ignored `graphify-out/` directory: `graph.html`, `graph.json` and `GRAPH_REPORT.md`.

It contains 335 nodes, 669 edges and 16 communities. The main connecting nodes are `OptikDbContext`, `GozRecetesi` and `OptikUrun`. Extracted references connect the context to customer, prescription, product and sale-line models. Direct source inspection was used to verify actual behavior.

Graph diagnostics found 101 dangling-endpoint references and 55 undirected same-endpoint edge collapses. The graph is a navigation aid, not a complete account of every relationship. Subagent token usage was not exposed by the execution environment; zero values in the cost file are placeholders, not measured usage. Generated local artifacts, databases and credentials are excluded from the repository changes.
