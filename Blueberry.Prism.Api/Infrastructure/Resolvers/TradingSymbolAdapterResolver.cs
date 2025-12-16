using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public class TradingSymbolAdapterResolver : ITradingSymbolAdapterResolver
{
    private readonly IServiceProvider _serviceProvider;

    public TradingSymbolAdapterResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ITradingSymbolAdapter Resolve(TradingPlatform tradingPlatform)
    {
        var adapterType = tradingPlatform switch
        {
            TradingPlatform.MT4 => typeof(Mt4TradingSymbolAdapter),
            TradingPlatform.MT5 => typeof(Mt5TradingSymbolAdapter),
            _ => throw new NotImplementedException(),
        };

        var symbolAdapter =
            _serviceProvider
                .GetServices(typeof(ITradingSymbolAdapter))
                .FirstOrDefault(service => service?.GetType() == adapterType)
            as ITradingSymbolAdapter;

        if (symbolAdapter is null)
            throw new Exception($"No adapter found for {tradingPlatform}");

        return symbolAdapter;
    }
}
