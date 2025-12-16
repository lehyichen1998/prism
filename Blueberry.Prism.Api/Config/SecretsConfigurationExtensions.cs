using Amazon;

namespace Blueberry.Prism.Api.Config;

public static class SecretsConfigurationExtensions
{
    public static IConfigurationBuilder AddAllSecrets(this IConfigurationBuilder builder)
    {
        var appName = "Blueberry.Prism";
        var tpiAppName = "BbmTech.TpIntegration";
        var mtiAppName = "BbmTech.MtIntegration.Api";

        builder
            .AddSecretsManager(
                region: RegionEndpoint.APSoutheast2,
                configurator: options =>
                {
                    options.SecretFilter = entry => entry.Name.StartsWith($"{appName}__");
                    options.KeyGenerator = (_, s) => s.Replace($"{appName}__", string.Empty);
                }
            )
            .AddSecretsManager(
                region: RegionEndpoint.APSoutheast2,
                configurator: options =>
                {
                    options.SecretFilter = entry => entry.Name.StartsWith("BbmTech.Core__");
                    options.KeyGenerator = (_, s) => s.Replace("BbmTech.Core__", string.Empty);
                }
            )
            .AddSecretsManager(
                region: RegionEndpoint.APSoutheast2,
                configurator: options =>
                {
                    options.SecretFilter = entry => entry.Name.StartsWith($"{tpiAppName}__");
                    options.KeyGenerator = (_, s) => s.Replace($"{tpiAppName}__", string.Empty);
                }
            )
            .AddSecretsManager(
                region: RegionEndpoint.APSoutheast2,
                configurator: options =>
                {
                    options.SecretFilter = entry => entry.Name.StartsWith($"{mtiAppName}__");
                    options.KeyGenerator = (_, s) => s.Replace($"{mtiAppName}__", string.Empty);
                }
            )
            .Build();

        return builder;
    }
}
