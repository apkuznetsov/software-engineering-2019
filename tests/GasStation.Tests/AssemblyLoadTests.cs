using System.Reflection;
using Xunit;

namespace GasStation.Tests
{
    // A green run has to execute a real assertion, so this one loads the domain assembly by name.
    public class AssemblyLoadTests
    {
        [Fact]
        public void CoreAssemblyIsBuiltAndLoadable()
        {
            var asm = Assembly.Load(new AssemblyName("GasStation.Core"));
            Assert.Equal("GasStation.Core", asm.GetName().Name);
        }
    }
}
