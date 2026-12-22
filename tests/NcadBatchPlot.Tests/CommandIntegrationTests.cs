using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Xunit;

namespace NcadBatchPlot.Tests;

public class CommandIntegrationTests
{
    [Fact]
    public void NanoCadReceivesNativeConfirmationAfterPickOnly()
    {
        Assert.True(ZwcadBatchPlot.SelectionMousePolicy.InterceptRightClick(picked: false));
        Assert.False(ZwcadBatchPlot.SelectionMousePolicy.InterceptRightClick(picked: true));
    }

    [Fact]
    public void StartupDoesNotCallTheCadMenuInstaller()
    {
        var graph = new PluginCallGraph(TestPaths.PluginPath);
        const string startup = "ZwcadBatchPlot.BatchPlotCommands::Initialize";

        Assert.True(graph.Contains(startup));
        Assert.Null(graph.FindPath(startup, "ZwcadBatchPlot.CadMenuInstaller::Install"));
    }

    [Fact]
    public void CommandGuideListsEveryRegisteredCommand()
    {
        using var stream = File.OpenRead(TestPaths.PluginPath);
        using var assembly = new PEReader(stream);
        var metadata = assembly.GetMetadataReader();
        var registered = ReadCommandNames(metadata).OrderBy(name => name, StringComparer.Ordinal).ToArray();
        var documented = Regex.Matches(File.ReadAllText(TestPaths.CommandGuidePath), @"(?m)^\|([^|]+)\|")
            .SelectMany(row => Regex.Matches(row.Groups[1].Value, @"`([^`]+)`"))
            .Select(command => command.Groups[1].Value)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.NotEmpty(registered);
        Assert.Equal(registered, documented);
    }

    private static IEnumerable<string> ReadCommandNames(MetadataReader metadata)
    {
        foreach (var handle in metadata.CustomAttributes)
        {
            var attribute = metadata.GetCustomAttribute(handle);
            if (attribute.Parent.Kind != HandleKind.MethodDefinition || attribute.Constructor.Kind != HandleKind.MemberReference)
            {
                continue;
            }

            var constructor = metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
            if (constructor.Parent.Kind != HandleKind.TypeReference)
            {
                continue;
            }

            var type = metadata.GetTypeReference((TypeReferenceHandle)constructor.Parent);
            if (!metadata.StringComparer.Equals(type.Name, "CommandMethodAttribute"))
            {
                continue;
            }

            var arguments = metadata.GetBlobReader(attribute.Value);
            arguments.ReadUInt16(); // Custom attribute prolog before the command name.
            yield return arguments.ReadSerializedString() ?? throw new InvalidDataException("A registered command has no name.");
        }
    }
}
