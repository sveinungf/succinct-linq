# Use `DistinctBy()` instead of `GroupBy()` with `First()`

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

These rules suggest replacing a `GroupBy` that selects the first element of each group with a `DistinctBy` equivalent.

Target framework: .NET 6+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2060 | `GroupBy(a).Select(g => g.First())` | `DistinctBy(a)` |
| SLQ2061 | `GroupBy(a, b).Select(g => g.First())` | `DistinctBy(a).Select(b)` |
| SLQ2062 | `GroupBy(a).Select(g => g.First().b)` | `DistinctBy(a).Select(g => g.b)` |

```diff
// Example that emits warning SLQ2060:
- var unique = elements.GroupBy(x => x.Id).Select(g => g.First());

// Suggested replacement:
+ var unique = elements.DistinctBy(x => x.Id);
```

```diff
// Example that emits warning SLQ2061:
- var unique = items.GroupBy(x => x.Id, x => x.ToString()).Select(g => g.First());

// Suggested replacement:
+ var unique = items.DistinctBy(x => x.Id).Select(x => x.ToString());
```

```diff
// Example that emits warning SLQ2062:
- var unique = items.GroupBy(x => x.Id).Select(g => g.First().Value);

// Suggested replacement:
+ var unique = items.DistinctBy(x => x.Id).Select(x => x.Value);
```

Note that for the case covered by rule SLQ2061, the `GroupBy` invokes the element selector (`b` in the table above) for every element.
However in the suggested `DistinctBy` replacement, the selector is invoked only for the first element of each distinct key.
If the selector has side effects or can throw, the refactored code may behave differently.
