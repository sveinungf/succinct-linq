# SuccinctLinq

SuccinctLinq is a set of Roslyn analyzers for C# that flag redundant and verbose LINQ expressions and suggest more concise equivalents.

Add the package to any C# project and the rules run as part of the normal build.

## How to install

SuccinctLinq is available as a [package on nuget.org](https://www.nuget.org/packages/SuccinctLinq.Analyzers).

### .NET CLI

```powershell
dotnet add package SuccinctLinq.Analyzers
```

### Package Manager

```powershell
Install-Package SuccinctLinq.Analyzers
```

### Directory.Packages.props

```xml
<GlobalPackageReference Include="SuccinctLinq.Analyzers" Version="0.4.0" />
```

## Rules

Every rule is enabled by default and reports as a warning. Some rules require a minimum target framework, so they might not emit any warning below it; for example, rule `SLQ2040` requires .NET 6 or later, because the suggested `MinBy(...)` replacement was introduced in .NET 6.

Detailed examples and caveats for each family of rules are in the [`docs/rules/`](https://github.com/sveinungf/succinct-linq/tree/main/docs/rules/) directory.

### Redundancy

| Rule | Description |
| --- | --- |
| [SLQ1010](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ101-distinct-to-hashset.md) | Remove redundant `Distinct()` before `ToHashSet()` |
| [SLQ1020](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ102-identity-element-selector.md) | Remove redundant `x => x` element selector in `GroupBy` |
| [SLQ1021](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ102-identity-element-selector.md) | Remove redundant `x => x` element selector in `ToDictionary` |
| [SLQ1022](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ102-identity-element-selector.md) | Remove redundant `x => x` element selector in `ToLookup` |
| [SLQ1030](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ103-select-identity.md) | Remove redundant `Select(x => x)` |
| [SLQ1040](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ104-todictionary-key-and-value-selectors.md) | Simplify `ToDictionary` on `KeyValuePair` sequences to the parameterless overload |
| [SLQ1041](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ104-todictionary-key-and-value-selectors.md) | Simplify `ToDictionary` on value tuple sequences to the parameterless overload |

### Simplification

| Rule | Description |
| --- | --- |
| [SLQ2010](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ201-select-with-index.md) | Use `Index()` instead of `Select` with index parameter |
| [SLQ2020](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ202-orderby-identity.md) | Use `Order()` instead of `OrderBy(x => x)` |
| [SLQ2030](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ203-orderbydescending-identity.md) | Use `OrderDescending()` instead of `OrderByDescending(x => x)` |
| [SLQ2040](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ204-orderby-first.md) | Use `MinBy()` instead of `OrderBy(...).FirstOrDefault()` |
| [SLQ2050](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ205-orderbydescending-first.md) | Use `MaxBy()` instead of `OrderByDescending(...).FirstOrDefault()` |
| [SLQ2060](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ206-groupby-select-first.md) | Use `DistinctBy()` instead of `GroupBy(...).Select(g => g.First())` |
| [SLQ2061](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ206-groupby-select-first.md) | Use `DistinctBy()` instead of `GroupBy` with element selector followed by `Select(g => g.First())` |
| [SLQ2062](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ206-groupby-select-first.md) | Use `DistinctBy().Select(...)` instead of `GroupBy(...).Select(g => g.First().<member>)` |
| [SLQ2070](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ207-groupby-todictionary-first.md) | Use `DistinctBy().ToDictionary(...)` instead of `GroupBy(...).ToDictionary(g => g.Key, g => g.First())` |
| [SLQ2071](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ207-groupby-todictionary-first.md) | Use `DistinctBy().ToDictionary(...)` instead of `GroupBy` with element selector followed by `ToDictionary(g => g.Key, g => g.First())` |
| [SLQ2072](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ207-groupby-todictionary-first.md) | Use `DistinctBy().ToDictionary(...)` instead of `GroupBy(...).ToDictionary(g => g.Key, g => g.First().<member>)` |
| [SLQ2080](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ208-distinctby-identity.md) | Use `Distinct()` instead of `DistinctBy(x => x)` |
| [SLQ2090](https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/SLQ209-groupby-todictionary-count.md) | Use `CountBy().ToDictionary()` instead of `GroupBy(...).ToDictionary(g => g.Key, g => g.Count())` |

## Suppressing warnings

You can suppress rule IDs in an
[`.editorconfig`](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/configuration-files)
file. The setting applies to all files matched by the section header, so it
can also be scoped to a folder or a single file:

```ini
[*.cs]
dotnet_diagnostic.SLQ1010.severity = none
```
