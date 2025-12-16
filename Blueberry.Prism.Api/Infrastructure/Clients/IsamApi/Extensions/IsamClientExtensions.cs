using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Services;

namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Extensions;

public static class IsamClientExtensions
{
    public static void AddIsamApiClient(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var baseUrl = configuration["Secrets:IsamUrl"];

        services.AddHttpClient<IIsamApiClient, IsamApiClient>(
            "Isam",
            client =>
            {
                if (string.IsNullOrEmpty(baseUrl))
                    throw new ArgumentException("Isam Api Url is not set");

                client.BaseAddress = new Uri($"{baseUrl}/");
                client.Timeout = TimeSpan.FromSeconds(300);
            }
        );
    }
}
