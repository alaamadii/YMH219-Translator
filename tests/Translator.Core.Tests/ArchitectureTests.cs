using Xunit;

namespace Translator.Core.Tests;

public class ArchitectureTests
{
    [Fact]
    public void AssemblyHasExpectedName()
    {
        Assert.Equal("Translator.Core", typeof(global::Translator.Core.AssemblyMarker).Assembly.GetName().Name);
    }

    [Fact]
    public void AssemblyDoesNotReferenceForbiddenLayers()
    {
        var references = typeof(global::Translator.Core.AssemblyMarker).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name is "Translator.App" or "System.Windows.Forms" or "Translator.Infrastructure");
    }
}
