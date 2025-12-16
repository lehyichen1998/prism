using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public class LiquidityAdapterResolver : ILiquidityAdapterResolver
{
    private readonly IServiceProvider _serviceProvider;

    public LiquidityAdapterResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ILiquidityABookAdapter ResolveABook(LiquidityProvider liquidityProvider)
    {
        var adapterType = liquidityProvider switch
        {
            LiquidityProvider.Finalto => typeof(FinaltoLiquidityAdapter),
            LiquidityProvider.FinaltoAu => typeof(FinaltoLiquidityAdapter),
            LiquidityProvider.Isam => typeof(IsamLiquidityAdapter),
            LiquidityProvider.OneZero26D => typeof(OneZero26DLiquidityAdapter),
            LiquidityProvider.Blueberry => typeof(MtReportingLiquidityAdapter),
            _ => throw new NotImplementedException(),
        };

        var liquidityAdapter =
            _serviceProvider
                .GetServices(typeof(ILiquidityABookAdapter))
                .FirstOrDefault(service =>
                    service is FinaltoLiquidityAdapter finaltoAdapter
                        ? finaltoAdapter.Provider == liquidityProvider
                        : service?.GetType() == adapterType
                ) as ILiquidityABookAdapter;

        if (liquidityAdapter is null)
            throw new Exception($"No liquidity A-Book adapter found for {liquidityProvider}");

        return liquidityAdapter;
    }

    public ILiquidityAdapter Resolve(LiquidityProvider liquidityProvider)
    {
        var adapterType = liquidityProvider switch
        {
            LiquidityProvider.Finalto => typeof(FinaltoLiquidityAdapter),
            LiquidityProvider.FinaltoAu => typeof(FinaltoLiquidityAdapter),
            LiquidityProvider.Isam => typeof(IsamLiquidityAdapter),
            LiquidityProvider.OneZero26D => typeof(OneZero26DLiquidityAdapter),
            _ => throw new NotImplementedException(),
        };

        var liquidityAdapter =
            _serviceProvider
                .GetServices(typeof(ILiquidityAdapter))
                .FirstOrDefault(service =>
                    service is FinaltoLiquidityAdapter finaltoAdapter
                        ? finaltoAdapter.Provider == liquidityProvider
                        : service?.GetType() == adapterType
                ) as ILiquidityAdapter;

        if (liquidityAdapter is null)
            throw new Exception($"No liquidity adapter found for {liquidityProvider}");

        return liquidityAdapter;
    }
}
