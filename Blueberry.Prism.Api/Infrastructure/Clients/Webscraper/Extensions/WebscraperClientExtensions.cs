using Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Services;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Extensions;

public static class WebscraperClientExtensions
{
    public static void AddWebscraperClient(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var baseUrl = configuration["Secrets:WebscraperUrl"];

        services.AddHttpClient<IWebscraperClient, WebscraperClient>(
            "Webscraper",
            client =>
            {
                if (string.IsNullOrEmpty(baseUrl))
                    throw new ArgumentException("Webscraper Url is not set");

                client.BaseAddress = new Uri($"{baseUrl}/");
                client.Timeout = TimeSpan.FromSeconds(300);
            }
        );
    }
}
