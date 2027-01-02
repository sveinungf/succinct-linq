## Overview

Succinct LINQ is a set of Roslyn analyzers for C# that suggest more succinct LINQ
expressions. The solution contains:

- `SuccinctLinq.Analyzers` — the analyzer package (targets `netstandard2.0`)
- `SuccinctLinq.Analyzers.Test` — xUnit v3 tests (targets `net11.0`, Microsoft.Testing.Platform)

Requires the .NET 11 SDK.

## Building

```sh
dotnet build
```

## Running tests

Tests use xUnit v3 on Microsoft.Testing.Platform (configured in `global.json`), so
`dotnet test` runs them directly:

```sh
dotnet test
```

You can also run the test host directly:

```sh
dotnet run --project SuccinctLinq.Analyzers.Test
```

### Filtering tests

Arguments after `--` are passed to the test host. Supported filters (run
`dotnet run --project SuccinctLinq.Analyzers.Test -- --help` for the full list;
`dotnet test -- --help` does not work):

```sh
# Run a single test method
dotnet test -- --filter-method "SuccinctLinq.Analyzers.Test.Tests.DistinctToHashSetAnalyzerTests.Distinct_ThenToHashSet_ReportWarning"

# Run all tests in a class (wildcards supported)
dotnet test -- --filter-class "SuccinctLinq.Analyzers.Test.Tests.DistinctToHashSetAnalyzerTests"

# Run all tests in a namespace
dotnet test -- --filter-namespace "SuccinctLinq.Analyzers.Test.Tests"

# VSTest-style filter syntax
dotnet test -- --filter "FullyQualifiedName~DistinctToHashSet"
```

## Adding a new analyzer rule

1. Add a `sealed` class named after the expression pattern the rule detects
   (e.g. `DistinctToHashSetAnalyzer` for `Distinct().ToHashSet()`,
   `OrderByIdentityAnalyzer` for `OrderBy(x => x)`) in
   `SuccinctLinq.Analyzers/Rules/`, deriving `DiagnosticAnalyzer` and decorated
   with `[DiagnosticAnalyzer(LanguageNames.CSharp)]`.
2. Assign the next available `SLQ`-prefixed rule ID. Rule IDs have four
   digits: the first digit is the category (`1` = Redundancy, `2` =
   Simplification), the next two digits identify the family, and the last
   digit identifies a variant within the family, starting at `0`. Very
   similar rules share a family when they detect the same redundancy and
   suggest the same kind of replacement, differing only in how the element
   is carried or projected or, for single-method rules, in which method
   is involved — e.g. a `KeyValuePair` vs `ValueTuple` element
   (`SLQ104x`), a `GroupBy` element selector or a member access on the
   first element (`SLQ206x` for `Select`, `SLQ209x` for `ToDictionary`),
   or an identity element selector on `GroupBy`, `ToDictionary`, or
   `ToLookup` (`SLQ102x`), where each rule drops the redundant `x => x`
   element selector and keeps the key selector (and comparer, if any).
   Ascending vs descending ordering, and chained rules whose terminal
   operation differs and whose replacement therefore differs, get
   separate families (e.g. `SLQ2020` vs `SLQ2030`, `SLQ2040` vs
   `SLQ2050`, `SLQ206x` vs `SLQ209x`). If the new rule belongs to an existing family,
   use the next unused last digit in that family (e.g. future redundant
   `Distinct()` rules use `SLQ101x`); otherwise allocate the next family
   number after the highest family number in the rule's category, with last
   digit `0`. Do not reuse family numbers vacated by merging, such as
   `105`, `207`, `208`, `210`, or `211`. Look in
   `AnalyzerReleases.Shipped.md` and `AnalyzerReleases.Unshipped.md` for the
   assigned rule IDs.
3. Register the rule in `SuccinctLinq.Analyzers/AnalyzerReleases.Unshipped.md`.
4. Reuse or extend the shared helpers in `SuccinctLinq.Analyzers/Extensions/`.
5. Add a test class in `SuccinctLinq.Analyzers.Test/Tests/` (see below).
6. Document the rule in `docs/rules/`: add the rule to the docs page
   for its family, named `SLQ<first three digits>-<slug>.md` (e.g.
   `docs/rules/SLQ102-identity-element-selector.md` for
   `SLQ1020`–`SLQ1022`). Create a new family page if the rule starts a
   new family. Put examples, target framework requirements, and
   caveats in the family page. Do not update `README.md` when adding a
   new rule; the README rules tables are only updated with new rules
   when the version is being bumped (see below).

When splitting or renumbering an existing rule, update the affected
docs page(s) in `docs/rules/` so they do not refer to a removed or
repurposed rule ID. Do not update `README.md` at that point either;
it is updated with the new rule IDs at the next version bump.

## Bumping the version

When bumping the version:

1. Move the rules listed in `AnalyzerReleases.Unshipped.md` into
   `AnalyzerReleases.Shipped.md` under a heading for the new release,
   and clear `AnalyzerReleases.Unshipped.md`.
2. Update the version in
   `SuccinctLinq.Analyzers/SuccinctLinq.Analyzers.csproj` and in the
   `Directory.Packages.props` example in `README.md`.
3. Update the rules tables in `README.md` to include the newly shipped
   rules (and to reflect any rules that were split or renumbered since
   the previous release), adding each rule ID as a link to its family
   page using an absolute GitHub URL of the form
   `https://github.com/sveinungf/succinct-linq/blob/main/docs/rules/<family-page>.md`
   (not a relative `docs/rules/...` path, so the link resolves in the
   packaged README), under `### Redundancy` or
   `### Simplification` as appropriate.

## Test conventions

- One `*Tests` class per analyzer in the namespace `SuccinctLinq.Analyzers.Test.Tests`.
- Test methods are named `<MethodUnderTest>_<Scenario>_<ExpectedResult>`,
  i.e. prefixed with the LINQ method the test exercises (e.g.
   `ToDictionary_IdentityElementSelector_ReportWarning` in
   `ToDictionaryIdentityElementSelectorAnalyzerTests`) and return `Task`.
- Each test class exposes `private static CancellationToken Token =>
  TestContext.Current.CancellationToken;` and passes it to the runner.
- Build the test with `AnalyzerTest.CreateContext<YourAnalyzer>()`, set
  `context.TestCode` as a raw string literal, mark expected diagnostics with
  `{|SLQ1010:Distinct()|}` markup, and return `context.RunAsync(Token)`.

## Constraints

- The analyzer project targets `netstandard2.0` (the Polyfill package supplies
  missing APIs). Keep analyzer code allocation-free (when feasible) and thread-safe;
  `EnforceExtendedAnalyzerRules` is enabled.
- `BannedSymbols.txt` bans `Enumerable.First`, `Nullable.Value`, and
  `ISymbol.ToDisplayString(SymbolDisplayFormat)` — check type names and
  namespaces instead of building display strings.
- Code style is enforced at build time by `.editorconfig` and a large set of
  analyzers (`AnalysisLevel` 10-all, `EnforceCodeStyleInBuild`).

## CI

GitHub Actions (`.github/workflows/dotnet.yml`) runs on Windows with:
`dotnet restore && dotnet build --no-restore && dotnet test --no-build
--report-trx --coverage --coverage-output-format cobertura`. Use the same
commands locally to match CI.
