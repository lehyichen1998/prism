using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Factories;

public class FinaltoApiClientFactory : IFinaltoApiClientFactory
{
    private readonly IConfiguration _configuration;

    public FinaltoApiClientFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IFinaltoApiClient Create(LiquidityProvider provider)
    {
        var credentials = GetCredentials(provider);
        return new FinaltoApiClient(credentials);
    }

    private FinaltoCredentials GetCredentials(LiquidityProvider provider)
    {
        return provider switch
        {
            LiquidityProvider.Finalto => new FinaltoCredentials
            {
                Username = _configuration["Secrets:FinaltoUsername"] ?? string.Empty,
                Password = _configuration["Secrets:FinaltoPassword"] ?? string.Empty,
                Url = _configuration["Secrets:FinaltoUrl"] ?? string.Empty,
                AccountId = int.Parse(_configuration["Secrets:FinaltoAccountId"] ?? "0"),
            },
            LiquidityProvider.FinaltoAu => new FinaltoCredentials
            {
                Username = _configuration["Secrets:FinaltoAuUsername"] ?? string.Empty,
                Password = _configuration["Secrets:FinaltoAuPassword"] ?? string.Empty,
                Url = _configuration["Secrets:FinaltoAuUrl"] ?? string.Empty,
                AccountId = int.Parse(_configuration["Secrets:FinaltoAuAccountId"] ?? "0"),
            },
            _ => throw new ArgumentException($"Unsupported Finalto provider: {provider}"),
        };
    }
}
