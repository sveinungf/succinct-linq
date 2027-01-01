# Use `Order()` instead of `OrderBy(x => x)`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

Ordering by the identity function `(x => x)` is equivalent to the more concise `Order()`.

Target framework: .NET 7+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2020 | `OrderBy(x => x)` | `Order()` |

```diff
// Example that emits warning SLQ2020:
- var sorted = items.OrderBy(x => x);

// Suggested replacement:
+ var sorted = items.Order();
```
