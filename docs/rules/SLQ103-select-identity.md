# Redundant `Select(x => x)` call

[← All rules](../../README.md#rules)

Category: Redundancy · Severity: Warning

| Rule | Before | After |
| --- | --- | --- |
| SLQ1030 | `items.Select(x => x)` | `items` |

```diff
// Example that emits warning SLQ1030:
- var nonEmpty = items.Where(x => x.Length > 0).Select(x => x);

// Suggested replacement:
+ var nonEmpty = items.Where(x => x.Length > 0);
```
