using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Services;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Extensions;

public static class Mt4ClientExtensions
{
    public static void AddMt4ApiClient(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var baseUrl = configuration["Mt4ApiSettings:BaseUrl"];

        services.AddHttpClient<IMt4ApiClient, Mt4ApiClient>(
            "MT4",
            client =>
            {
                if (string.IsNullOrEmpty(baseUrl))
                    throw new ArgumentException("Mt4 Integration Api Base Url is not set");

                client.DefaultRequestHeaders.Add(
                    "X-Api-Key",
                    configuration["Mt4ApiSettings:ApiKey"]
                );
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(300);
            }
        );
    }
}
