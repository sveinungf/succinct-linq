# Use `CountBy()` instead of `GroupBy()` when creating a dictionary of counts

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

Grouping elements by a key and counting the elements in each group is exactly what `CountBy` produces, followed by `ToDictionary()`.

Target framework: .NET 9+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2090 | `GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.Count())` | `CountBy(x => x.Id).ToDictionary()` |

```diff
// Example that emits warning SLQ2090:
- var counts = items.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.Count());

// Suggested replacement:
+ var counts = items.CountBy(x => x.Id).ToDictionary();
```
