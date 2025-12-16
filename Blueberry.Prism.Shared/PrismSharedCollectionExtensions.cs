using Blueberry.Prism.Api.Application.Facades;
using Blueberry.Prism.Shared.Facade;
using Microsoft.Extensions.DependencyInjection;

namespace Blueberry_Prism.Shared;

public static class PrismSharedCollectionExtensions
{
    public static IServiceCollection AddPrismSharedServices(this IServiceCollection services)
    {
        services.AddScoped<ITradingPriceFacade, TradingPriceFacade>();
        return services;
    }
}
