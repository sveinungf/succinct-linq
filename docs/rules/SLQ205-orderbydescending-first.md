# Use `MaxBy()` instead of ordering followed by `FirstOrDefault()`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

This rule suggests replacing `OrderByDescending()` followed by `FirstOrDefault()` with a `MaxBy()` when only the first element is needed.

Target framework: .NET 6+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2050 | `OrderByDescending(a).FirstOrDefault()` | `MaxBy(a)` |

```diff
// Example that emits warning SLQ2050:
- var longest = items.OrderByDescending(x => x.Length).FirstOrDefault();

// Suggested replacement:
+ var longest = items.MaxBy(x => x.Length);
```

Note that this applies only to sequences whose elements are nullable types, because on an empty sequence of non-nullable value types the behavior would change: `MaxBy` throws, while `FirstOrDefault` returns the default value.

When a custom comparer is used, the key type must also be a non-nullable value type, because the comparer may rank null keys above non-null keys.
Without a custom comparer, `OrderByDescending` orders null keys last while `MaxBy` ignores null keys, so both select the same element.
