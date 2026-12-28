using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace OpenTicker.SourceGenerator.Tests;

/// <summary>
/// The generated code must compile for every return type a job can have, and wait for the ones that are tasks.
/// </summary>
public class ReturnTypeTests
{
    [Theory]
    [InlineData("public void Run() { }", false)]
    [InlineData("public static void Run(CancellationToken ct) { }", false)]
    [InlineData("public int Run() => 1;", false)]
    [InlineData("public void Run(TickerFunctionContext<string> context) { }", false)]
    [InlineData("public Task Run() => Task.CompletedTask;", true)]
    [InlineData("public System.Threading.Tasks.Task Run() => Task.CompletedTask;", true)]
    [InlineData("public Task<int> Run() => Task.FromResult(1);", true)]
    [InlineData("public ValueTask Run() => default;", true)]
    [InlineData("public ValueTask<int> Run(TickerFunctionContext<string> context) => default;", true)]
    public void GeneratedCode_Compiles_AndAwaitsOnlyTasks(string method, bool awaited)
    {
        var (compilation, _) = Generate(method);

        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));
        var factory = compilation.SyntaxTrees.Single(t => t.FilePath.EndsWith("OpenTickerInstanceFactory.g.cs")).ToString();
        var call = factory.Split('\n').Single(line => line.Contains(".Run("));
        Assert.Equal(awaited, call.Contains("await "));
    }

    [Fact]
    public void AsyncVoid_IsAnError()
    {
        var (_, diagnostics) = Generate("public async void Run() => await Task.Yield();");

        Assert.Contains(diagnostics, d => d.Id == "TQ012");
    }

    private static (Compilation Compilation, IReadOnlyList<Diagnostic> Diagnostics) Generate(string method)
    {
        var source = $$"""
            using System.Threading;
            using System.Threading.Tasks;
            using OpenTicker.Utilities.Base;

            namespace TestApp
            {
                public class Jobs
                {
                    [TickerFunction("Job")]
                    {{method}}
                }
            }
            """;

        var parseOptions = new CSharpParseOptions(LanguageVersion.Preview);
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(OpenTicker.Utilities.TickerFunctionProvider).Assembly.Location)
            .Distinct()
            .Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create(
            "TestApp",
            [CSharpSyntaxTree.ParseText(source, parseOptions)],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        CSharpGeneratorDriver
            .Create([new OpenTickerIncrementalSourceGenerator().AsSourceGenerator()], parseOptions: parseOptions)
            .RunGeneratorsAndUpdateCompilation(compilation, out var result, out var diagnostics);

        return (result, diagnostics);
    }
}
