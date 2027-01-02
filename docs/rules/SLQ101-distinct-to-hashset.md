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

The analyzer only reports when both calls use the default equality comparer
(no comparer argument, `null`, or `default`) or when both use the same
`StringComparer` member (for example, `StringComparer.Ordinal`).
A shared custom comparer instance, such as a variable holding an
`IEqualityComparer<T>`, is not recognized, so the analyzer will not report
in that case even though the comparers are the same.
