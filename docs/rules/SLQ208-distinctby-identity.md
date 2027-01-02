# Use `Distinct()` instead of `DistinctBy(x => x)`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

Distinct by the identity function `(x => x)` is equivalent to the more concise `Distinct()`.

Target framework: .NET 6+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2080 | `DistinctBy(x => x)` | `Distinct()` |

```diff
// Example that emits warning SLQ2080:
- var unique = items.DistinctBy(x => x);

// Suggested replacement:
+ var unique = items.Distinct();
```
