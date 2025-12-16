namespace Blueberry.Prism.Api.Application.Services;

using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Resolvers;

public class TradingServerExternalService : ITradingServerExternalService
{
    private readonly ITradingServerAdapterResolver _tradingServerAdapterResolver;

    public TradingServerExternalService(ITradingServerAdapterResolver tradingServerAdapterResolver)
    {
        _tradingServerAdapterResolver = tradingServerAdapterResolver;
    }

    public async Task<TradingServerPerformanceInfoDto?> GetPerformanceInfo(
        TradingServerDto tradingServer
    )
    {
        var adapter = _tradingServerAdapterResolver.Resolve(tradingServer.Platform);
        return await adapter.GetPerformanceInfo(tradingServer.Name);
    }
}
