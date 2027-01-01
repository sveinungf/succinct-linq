# Redundant identity element selector

[← All rules](../../README.md#rules)

Category: Redundancy · Severity: Warning

These rules suggest removing `x => x` element selectors when there is an equivalent overload that does not require it.
The rules check `GroupBy`, `ToDictionary`, and `ToLookup` calls.

| Rule | Before | After |
| --- | --- | --- |
| SLQ1020 | `GroupBy(a, x => x)` | `GroupBy(a)` |
| SLQ1021 | `ToDictionary(a, x => x)` | `ToDictionary(a)` |
| SLQ1022 | `ToLookup(a, x => x)` | `ToLookup(a)` |

```diff
// Example that emits warning SLQ1020:
- var byLength = words.GroupBy(x => x.Length, x => x);

// Suggested replacement:
+ var byLength = words.GroupBy(x => x.Length);
```

```diff
// Example that emits warning SLQ1021:
- var byLength = words.ToDictionary(x => x.Length, x => x);

// Suggested replacement:
+ var byLength = words.ToDictionary(x => x.Length);
```

```diff
// Example that emits warning SLQ1022:
- var byLength = words.ToLookup(x => x.Length, x => x);

// Suggested replacement:
+ var byLength = words.ToLookup(x => x.Length);
```
