using Xunit;

namespace Translator.Infrastructure.Tests;

public class ArchitectureTests
{
    [Fact]
    public void AssemblyHasExpectedName()
    {
        Assert.Equal("Translator.Infrastructure", typeof(global::Translator.Infrastructure.AssemblyMarker).Assembly.GetName().Name);
    }

    [Fact]
    public void AssemblyDoesNotReferenceForbiddenLayers()
    {
        var references = typeof(global::Translator.Infrastructure.AssemblyMarker).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name is "Translator.App" or "System.Windows.Forms");
    }
}
