using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Factories;

public interface IFinaltoApiClientFactory
{
    IFinaltoApiClient Create(LiquidityProvider provider);
}
