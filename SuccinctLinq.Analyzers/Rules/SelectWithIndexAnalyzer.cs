using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using SuccinctLinq.Analyzers.Extensions;
using System.Collections.Immutable;

namespace SuccinctLinq.Analyzers.Rules;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SelectWithIndexAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Descriptor = new(
        id: "SLQ2010",
        title: "Select can be simplified",
        messageFormat: "Use Index() instead",
        category: "Simplification",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A Select that only returns the element and its index, such as (x, i) => (x, i) or (x, i) => new { x, i }, can be replaced with the more concise Index. Note that Index yields the index before the element.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Descriptor];

    public override void Initialize(AnalysisContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(startContext =>
        {
            // The Index() method is only available in .NET 9 and later.
            if (startContext.Compilation.IsTargetFrameworkAtLeast(9))
                startContext.RegisterOperationAction(Analyze, OperationKind.Invocation);
        });
    }

    private static void Analyze(OperationAnalysisContext context)
    {
        if (context.Operation is not IInvocationOperation select ||
            !select.TargetMethod.IsSelectWithTwoParametersMethod ||
            !HasTwoParameterIdentitySelector(select))
        {
            return;
        }

        if (select.Syntax is not InvocationExpressionSyntax invocation)
            return;

        var location = invocation.GetMethodCallLocation();
        context.ReportDiagnostic(Diagnostic.Create(Descriptor, location));
    }

    private static bool HasTwoParameterIdentitySelector(IInvocationOperation select)
    {
        if (!select.TryGetLambdaArgument(1, out var selectorLambda))
            return false;

        if (selectorLambda.Symbol.Parameters is not [var element, var index])
            return false;

        // A lambda that simply returns its parameters compiles to a block
        // containing a single return operation.
        if (selectorLambda.Body.Operations is not [IReturnOperation { ReturnedValue: { } value }])
            return false;

        value = value.UnwrapConversions();

        IOperation? first = null;
        IOperation? second = null;

        if (value is ITupleOperation { Elements.Length: 2 } tuple)
        {
            first = tuple.Elements.ElementAtOrDefault(0);
            second = tuple.Elements.ElementAtOrDefault(1);
        }
        else if (value is IAnonymousObjectCreationOperation
        {
            Initializers: [IAssignmentOperation { } a, IAssignmentOperation { } b]
        })
        {
            first = a.Value;
            second = b.Value;
        }

        if (first is null || second is null)
            return false;

        return HasTwoParameterIdentitySelector(first, second, element, index);
    }

    private static bool HasTwoParameterIdentitySelector(
        IOperation first,
        IOperation second,
        IParameterSymbol element,
        IParameterSymbol index)
    {
        // Index() yields the element unchanged and an int index, so the
        // element and the index must each be referenced without any
        // conversion; a conversion such as (string)x or (long)i would
        // change a result type.
        return first.ReferencesParameter(element) && second.ReferencesParameter(index)
            || second.ReferencesParameter(element) && first.ReferencesParameter(index);
    }
}
