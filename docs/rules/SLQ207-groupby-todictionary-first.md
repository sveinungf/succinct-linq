# Use `DistinctBy()` instead of `GroupBy()` when creating a dictionary of firsts

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

These rules suggest replacing a `GroupBy` followed by a `ToDictionary` that maps each key to the first element of its group (or a member of it) with a `DistinctBy` followed by a `ToDictionary`.

Target framework: .NET 6+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2070 | `GroupBy(a).ToDictionary(g => g.Key, g => g.First())` | `DistinctBy(a).ToDictionary(a)` |
| SLQ2071 | `GroupBy(a, b).ToDictionary(g => g.Key, g => g.First())` | `DistinctBy(a).ToDictionary(a, b)` |
| SLQ2072 | `GroupBy(a).ToDictionary(g => g.Key, g => g.First().m)` | `DistinctBy(a).ToDictionary(a, g => g.m)` |

```diff
// Example that emits warning SLQ2070:
- var byId = items.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());

// Suggested replacement:
+ var byId = items.DistinctBy(x => x.Id).ToDictionary(x => x.Id);
```

```diff
// Example that emits warning SLQ2071:
- var byId = items.GroupBy(x => x.Id, x => x.Value).ToDictionary(g => g.Key, g => g.First());

// Suggested replacement:
+ var byId = items.DistinctBy(x => x.Id).ToDictionary(x => x.Id, x => x.Value);
```

```diff
// Example that emits warning SLQ2072:
- var byId = items.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First().Value);

// Suggested replacement:
+ var byId = items.DistinctBy(x => x.Id).ToDictionary(x => x.Id, x => x.Value);
```

Note that `GroupBy` evaluates the key selector once per element and the result is cached, while in the suggested replacement the key selector is evaluated twice.
The key selector must be a pure expression to avoid changing the behavior of the code.

Note that for SLQ2071, `GroupBy` invokes the element selector (`b` in the table above) for every element, while in the suggested `DistinctBy` replacement it is invoked only for the first element of each distinct key.
If the selector has side effects, the suggested replacement may behave differently.
