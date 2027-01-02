# Use `MinBy()` instead of ordering followed by `FirstOrDefault()`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

This rule suggests replacing `OrderBy()` followed by `FirstOrDefault()` with a `MinBy()` when only the first element is needed.

Target framework: .NET 6+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2040 | `OrderBy(a).FirstOrDefault()` | `MinBy(a)` |

```diff
// Example that emits warning SLQ2040:
- var shortest = items.OrderBy(x => x.Length).FirstOrDefault();

// Suggested replacement:
+ var shortest = items.MinBy(x => x.Length);
```

Note that this applies only to sequences whose elements are nullable types, because on an empty sequence of non-nullable value types the behavior would change: `MinBy` throws, while `FirstOrDefault` returns the default value.

The key type must also be a non-nullable value type, because `OrderBy` orders null keys first while `MinBy` ignores them.
