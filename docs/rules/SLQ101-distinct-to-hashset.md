# Redundant `Distinct()` call

[← All rules](../../README.md#rules)

Category: Redundancy · Severity: Warning

This rule suggests removing `Distinct()` calls that are immediately followed by `ToHashSet()`, since `ToHashSet()` already removes duplicates.

| Rule | Before | After |
| --- | --- | --- |
| SLQ1010 | `Distinct().ToHashSet()` | `ToHashSet()` |

```diff
// Example that emits warning SLQ1010:
- return items.Distinct().ToHashSet();

// Suggested replacement:
+ return items.ToHashSet();
```

If a comparer is used, both `Distinct()` and `ToHashSet()` must use the same comparer.
Otherwise the behavior of the code may change, and the analyzer will not suggest the replacement.
