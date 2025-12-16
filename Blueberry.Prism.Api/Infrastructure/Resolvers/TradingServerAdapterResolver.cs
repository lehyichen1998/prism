using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public class TradingServerAdapterResolver : ITradingServerAdapterResolver
{
    private readonly IServiceProvider _serviceProvider;

    public TradingServerAdapterResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ITradingServerAdapter Resolve(TradingPlatform tradingPlatform)
    {
        var adapterType = tradingPlatform switch
        {
            TradingPlatform.MT4 => typeof(Mt4TradingServerAdapter),
            TradingPlatform.MT5 => typeof(Mt5TradingServerAdapter),
            _ => throw new NotImplementedException(),
        };

        var tradingServerAdapter =
            _serviceProvider
                .GetServices(typeof(ITradingServerAdapter))
                .FirstOrDefault(service => service?.GetType() == adapterType)
            as ITradingServerAdapter;

        if (tradingServerAdapter is null)
            throw new Exception($"No adapter found for {tradingPlatform}");

        return tradingServerAdapter;
    }
}
