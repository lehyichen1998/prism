using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Resolvers;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingPriceService : ITradingPriceService
{
    private readonly ITradingServerService _tradingServerService;
    private readonly ITradingPriceAdapterResolver _tradingPriceAdapterResolver;
    private readonly ILogger<TradingPriceService> _logger;

    public TradingPriceService(
        ITradingServerService tradingServerService,
        ITradingPriceAdapterResolver tradingPriceAdapterResolver,
        ILogger<TradingPriceService> logger)
    {
        _tradingServerService = tradingServerService;
        _tradingPriceAdapterResolver = tradingPriceAdapterResolver;
        _logger = logger;
    }

    public async Task<IEnumerable<TradingPriceDto>> CheckPriceStatus()
    {
        var tradingServers = await _tradingServerService.GetTradingServers();
        var tasks = tradingServers.Select(async server =>
        {
            try
            {
                var adapter = _tradingPriceAdapterResolver.Resolve(server.Platform);
                var result = await adapter.GetStalePrices(server.Name);
                return result;
            }
            catch (Exception e)
            {
                _logger.LogError(
                            e,
                            "Error getting price status: {Message} {Trace} for server {Server}",
                            e.Message,
                            e.StackTrace,
                            server.Name
                        );
                return Enumerable.Empty<TradingPriceDto>();                
            }
        });

        var results = await Task.WhenAll(tasks);

        return results.SelectMany(s => s).ToList();
    }
}
