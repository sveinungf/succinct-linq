# Use `Index()` instead of `Select` with index parameter

[← All rules](../../README.md#rules)

Category: Simplification · Severity: Warning

`Select` has an overload that provides the index of each element.
If only a tuple of the element and index are needed, the more concise `Index()` method can be used instead.
This also applies to anonymous objects containing only the element and index.

Target framework: .NET 9+

| Rule | Before | After |
| --- | --- | --- |
| SLQ2010 | `Select((x, i) => (i, x))` | `Index()` |

```diff
// Example that emits warning SLQ2010:
- var indexed = items.Select((item, index) => (index, item));

// Suggested replacement:
+ var indexed = items.Index();
```

Note that `Index()` yields the index before the element, so the replacement may require changing the order of the tuple elements.

Note that for anonymous objects, the replacement is not a drop-in: `Index()` returns a `(int Index, T Item)` tuple, not an anonymous object. Member accesses therefore need to change, e.g. `new { Value = x, Count = i }` becomes a tuple accessed as `.Item` and `.Index` instead of `.Value` and `.Count`.
