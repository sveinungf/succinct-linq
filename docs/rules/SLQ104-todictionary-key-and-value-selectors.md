# Redundant `Key` and `Value` selectors in `ToDictionary`

[← All rules](../../README.md#rules)

Category: Redundancy · Severity: Warning

These rules suggest removing redundant selectors in a `ToDictionary` call when there is an equivalent parameterless overload.

Target framework: .NET 8+

| Rule | Before | After |
| --- | --- | --- |
| SLQ1040 | `keyValuePairs.ToDictionary(x => x.Key, x => x.Value)` | `keyValuePairs.ToDictionary()` |
| SLQ1041 | `tuples.ToDictionary(x => x.Item1, x => x.Item2)` | `tuples.ToDictionary()` |

```diff
// Example that emits warning SLQ1040:
- var dictionary = pairs.ToDictionary(x => x.Key, x => x.Value);

// Suggested replacement:
+ var dictionary = pairs.ToDictionary();
```

```diff
var tuples = new List<(int Id, string Name)>();

// Example that emits warning SLQ1041:
- var dictionary = tuples.ToDictionary(x => x.Id, x => x.Name);

// Suggested replacement:
+ var dictionary = tuples.ToDictionary();
```
