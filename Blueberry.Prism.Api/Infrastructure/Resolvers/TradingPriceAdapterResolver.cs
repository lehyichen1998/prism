using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public class TradingPriceAdapterResolver : ITradingPriceAdapterResolver
{
    private readonly IServiceProvider _serviceProvider;

    public TradingPriceAdapterResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ITradingPriceAdapter Resolve(TradingPlatform tradingPlatform)
    {
        var adapterType = tradingPlatform switch
        {
            TradingPlatform.MT5 => typeof(Mt5TradingPriceAdapter),
            _ => throw new NotImplementedException(),
        };

        var symbolAdapter =
            _serviceProvider
                .GetServices(typeof(ITradingPriceAdapter))
                .FirstOrDefault(service => service?.GetType() == adapterType)
            as ITradingPriceAdapter;

        if (symbolAdapter is null)
            throw new Exception($"No adapter found for {tradingPlatform}");

        return symbolAdapter;
    }
}
