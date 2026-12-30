using System.Reflection;
using ModelContextProtocol.Server;

namespace McpNotebookLM.Tests;

public class PackageReadmeTests
{
    [Fact]
    public void ReadmeDoPacoteCitaCadaFerramenta()
    {
        var readme = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "README.md"));
        var names = typeof(McpNotebookLM.Tools.NotebookLmTools).Assembly
            .GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            .Select(method => method.GetCustomAttribute<McpServerToolAttribute>()?.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .Distinct()
            .ToList();

        Assert.NotEmpty(names);
        var missing = names.Where(name => !readme.Contains(name, StringComparison.Ordinal)).ToList();
        Assert.True(missing.Count == 0, "README.md do pacote não cita: " + string.Join(", ", missing));
    }
}
