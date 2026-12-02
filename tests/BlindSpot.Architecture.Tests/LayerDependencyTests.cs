using System.Xml.Linq;
using Xunit;

namespace BlindSpot.Architecture.Tests;

public sealed class LayerDependencyTests
{
    private static readonly string Root =
        FindRepositoryRoot();

    [Fact]
    public void Domain_Should_Not_Depend_On_Other_Projects()
    {
        var references = GetProjectReferences("Domain");

        Assert.Empty(references);
    }

    [Fact]
    public void Application_Should_Only_Depend_On_Domain()
    {
        var references = GetProjectReferences("Application");

        Assert.Equal(
            new[] { "BlindSpot.Domain" },
            references);
    }

    [Fact]
    public void Infrastructure_Should_Depend_On_Inner_Layers()
    {
        var references = GetProjectReferences("Infrastructure");

        Assert.Equal(
            new[]
            {
                "BlindSpot.Application",
                "BlindSpot.Domain"
            },
            references);
    }

    [Fact]
    public void Presentation_Should_Depend_On_Application_And_Infrastructure()
    {
        var references = GetProjectReferences("Presentation");

        Assert.Equal(
            new[]
            {
                "BlindSpot.Application",
                "BlindSpot.Infrastructure"
            },
            references);
    }

    [Theory]
    [InlineData("Domain")]
    [InlineData("Application")]
    [InlineData("Infrastructure")]
    [InlineData("Presentation")]
    public void Production_Projects_Should_Target_DotNet10(
        string layer)
    {
        var document = LoadProject(layer);

        var framework = document
            .Descendants("TargetFramework")
            .Single()
            .Value;

        Assert.Equal("net10.0", framework);
    }

    private static string[] GetProjectReferences(string layer)
    {
        return LoadProject(layer)
            .Descendants("ProjectReference")
            .Select(reference =>
                reference.Attribute("Include")?.Value
                ?? throw new InvalidOperationException(
                    "Project reference without Include attribute."))
            .Select(path => path.Replace('\\', '/'))
            .Select(path =>
                Path.GetFileNameWithoutExtension(path))
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
    }

    private static XDocument LoadProject(string layer)
    {
        var projectName = $"BlindSpot.{layer}";

        var path = Path.Combine(
            Root,
            "src",
            projectName,
            $"{projectName}.csproj");

        return XDocument.Load(path);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory =
            new(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var solutionPath = Path.Combine(
                directory.FullName,
                "BlindSpot.slnx");

            if (File.Exists(solutionPath))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            "BlindSpot repository root was not found.");
    }
}
