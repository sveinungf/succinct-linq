# Use `OrderDescending()` instead of `OrderByDescending(x => x)`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

Ordering by the identity function `(x => x)` in descending order is equivalent to the more concise `OrderDescending()`.

Target framework: .NET 7+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2030 | `OrderByDescending(x => x)` | `OrderDescending()` |

```diff
// Example that emits warning SLQ2030:
- var sorted = items.OrderByDescending(x => x);

// Suggested replacement:
+ var sorted = items.OrderDescending();
```
