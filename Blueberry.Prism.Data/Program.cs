using Amazon;
using Blueberry.Prism.Data.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public static class Program
{
    private const string DbCredentials = "Blueberry.Prism__DbCredentials";

    private static async Task Main(string[] args)
    {
        await CreateHostBuilder(args).Build().RunAsync();
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration(builder =>
                builder.AddSecretsManager(
                    region: RegionEndpoint.APSoutheast2,
                    configurator: options =>
                    {
                        options.SecretFilter = entry => entry.Name.Equals(DbCredentials);
                        options.KeyGenerator = (_, s) => s.Replace(DbCredentials, "DbCredentials");
                    }
                )
            )
            .ConfigureServices(
                (builder, services) =>
                {
                    services.AddDbContext<PrismDbContext>();
                }
            );
    }
}
