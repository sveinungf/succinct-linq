using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using SuccinctLinq.Analyzers.Rules;
using SuccinctLinq.Analyzers.Test.Helpers;

namespace SuccinctLinq.Analyzers.Test.Tests;

public class GroupByIdentityElementSelectorAnalyzerTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Fact]
    public Task GroupBy_IdentityElementSelector_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.{|SLQ1020:GroupBy(x => x.Length, x => x)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_IdentityElementSelectorInChain_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.Where(x => x.Length > 0).{|SLQ1020:GroupBy(x => x.Length, x => x)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_IdentityElementSelectorWithComparer_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.{|SLQ1020:GroupBy(x => x.Length, x => x, EqualityComparer<int>.Default)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_StaticInvocation_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return Enumerable.{|SLQ1020:GroupBy(items, x => x.Length, x => x)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_OutOfOrderNamedArguments_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.{|SLQ1020:GroupBy(elementSelector: x => x, keySelector: x => x.Length)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_IdentityElementSelectorWithSameTypeCast_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.{|SLQ1020:GroupBy(x => x.Length, x => (string)x)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_IdentityElementSelectorNullableSource_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            #nullable enable

            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string?>> MyMethod(IEnumerable<string?> items)
                {
                    return items.{|SLQ1020:GroupBy(x => x!.Length, x => x)|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_ElementSelectorChangesNullability_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            #nullable enable

            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string?> items)
                {
                    return items.GroupBy(x => x!.Length, x => x!);
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_StatementBodyIdentityLambda_ReportWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.{|SLQ1020:GroupBy(x => x.Length, x => { return x; })|};
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_DifferentElementSelector_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.GroupBy(x => x.Length, x => x.Length.ToString());
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_DifferentElementType_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<string, int>> MyMethod(IEnumerable<string> items)
                {
                    return items.GroupBy(x => x, x => x.Length);
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_WithoutElementSelector_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<IGrouping<int, string>> MyMethod(IEnumerable<string> items)
                {
                    return items.GroupBy(x => x.Length);
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task GroupBy_WithResultSelector_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static IEnumerable<int> MyMethod(IEnumerable<string> items)
                {
                    return items.GroupBy(x => x.Length, x => x, (length, group) => group.Count(), EqualityComparer<int>.Default);
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }

    [Fact]
    public Task ToDictionary_IdentityElementSelector_NoWarning()
    {
        // Arrange
        var context = AnalyzerTest.CreateContext<GroupByIdentityElementSelectorAnalyzer>();
        context.TestCode = """
            namespace MyNamespace;

            public static class MyClass
            {
                public static Dictionary<int, string> MyMethod(IEnumerable<string> items)
                {
                    return items.ToDictionary(x => x.Length, x => x);
                }
            }
            """;

        // Act & Assert
        return context.RunAsync(Token);
    }
}
