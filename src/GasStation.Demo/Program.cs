using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace GasStation.Demo
{
    // The browser front end over GasStation.Core. There is no server behind it: the page downloads the
    // domain assembly and runs the same rules there, which is why the samples below arrive embedded.
    public static class Program
    {
        public static Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");

            return builder.Build().RunAsync();
        }
    }
}
