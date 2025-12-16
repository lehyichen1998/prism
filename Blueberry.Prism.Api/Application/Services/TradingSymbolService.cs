using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Resolvers;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingSymbolService : ITradingSymbolService
{
    private readonly ITradingServerService _tradingServerService;
    private readonly ITradingSymbolAdapterResolver _tradingSymbolAdapterResolver;
    private readonly ILogger<TradingSymbolService> _logger;

    public TradingSymbolService(
        ITradingServerService tradingServerService,
        ITradingSymbolAdapterResolver tradingSymbolAdapterResolver,
        ILogger<TradingSymbolService> logger
    )
    {
        _tradingServerService = tradingServerService;
        _tradingSymbolAdapterResolver = tradingSymbolAdapterResolver;
        _logger = logger;
    }

    public async Task<IEnumerable<TradingSymbolDto>> GetTradingSymbols()
    {
        var tradingServers = await _tradingServerService.GetTradingServers(null, true);
        var tasks = tradingServers.Select(async server =>
        {
            try
            {
                var adapter = _tradingSymbolAdapterResolver.Resolve(server.Platform);
                var result = await adapter.GetTradingSymbols(server.Name);
                return result;
            }
            catch (Exception e)
            {
                _logger.LogError(
                    "Error getting trading symbols: {Message} {Trace} for server {Server}",
                    e.Message,
                    e.StackTrace,
                    server.Name
                );
                return Enumerable.Empty<TradingSymbolDto>();
            }
        });

        var results = await Task.WhenAll(tasks);

        return results.SelectMany(s => s).ToList();
    }

    public async Task<IEnumerable<TradingSymbolSecurityDto>> GetSecurities()
    {
        var tradingServers = await _tradingServerService.GetTradingServers(null, true);
        var tasks = tradingServers.Select(async server =>
        {
            var adapter = _tradingSymbolAdapterResolver.Resolve(server.Platform);
            var result = await adapter.GetSecurities(server.Name);
            return result;
        });

        var results = await Task.WhenAll(tasks);

        return results.SelectMany(s => s).ToList();
    }

    public async Task UpdateSwap(UpdateSwapForm updateSwapForm)
    {
        var tradingServers = await _tradingServerService.GetTradingServers(
            updateSwapForm.TradingPlatform,
            true
        );
        var tasks = tradingServers.Select(server =>
        {
            var adapter = _tradingSymbolAdapterResolver.Resolve(server.Platform);
            var result = adapter.UpdateSwap(server.Name, updateSwapForm);

            return result;
        });

        await Task.WhenAll(tasks);
    }

    public async Task CreateHoliday(CreateHolidayForm createHolidayForm)
    {
        var tradingServers = await _tradingServerService.GetTradingServers(
            createHolidayForm.TradingPlatform,
            true
        );

        var tasks = tradingServers
            .Where(server =>
                createHolidayForm.TradingServer == null
                || server.Name == createHolidayForm.TradingServer
            )
            .Select(server =>
            {
                var adapter = _tradingSymbolAdapterResolver.Resolve(server.Platform);
                var result = adapter.CreateHoliday(server.Name, createHolidayForm);

                return result;
            });

        await Task.WhenAll(tasks);
    }

    public async Task UpdateSessions(UpdateSessionForm updateSessionForm)
    {
        var tradingServers = await _tradingServerService.GetTradingServers(
            updateSessionForm.TradingPlatform,
            true
        );
        var tasks = tradingServers.Select(server =>
        {
            var adapter = _tradingSymbolAdapterResolver.Resolve(server.Platform);
            var result = adapter.UpdateSessions(server.Name, updateSessionForm);

            return result;
        });

        await Task.WhenAll(tasks);
    }
}
