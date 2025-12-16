using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Services;

namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Extensions;

public static class OneZero26DClientExtensions
{
    public static void AddOneZero26DApiClient(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var baseUrl = configuration["Secrets:OneZero26DUrl"];

        services.AddHttpClient<IOneZero26DApiClient, OneZero26DApiClient>(
            "OneZero26D",
            client =>
            {
                if (string.IsNullOrEmpty(baseUrl))
                    throw new ArgumentException("OneZero 26D Api Url is not set");

                client.BaseAddress = new Uri($"{baseUrl}/");
                client.Timeout = TimeSpan.FromSeconds(300);
            }
        );
    }
}
