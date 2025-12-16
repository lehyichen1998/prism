using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Facades;

public class TradingServerFacade : ITradingServerFacade
{
    private readonly ITradingServerService _tradingServerService;
    private readonly ITradingServerExternalService _tradingServerExternalService;
    private readonly ITradingServerSlackService _tradingServerSlackService;

    public TradingServerFacade(
        ITradingServerService tradingServerService,
        ITradingServerExternalService tradingServerExternalService,
        ITradingServerSlackService tradingServerSlackService
    )
    {
        _tradingServerService = tradingServerService;
        _tradingServerExternalService = tradingServerExternalService;
        _tradingServerSlackService = tradingServerSlackService;
    }

    public async Task<IEnumerable<TradingServerDto>> GetTradingServers(
        TradingPlatform? platform = null,
        bool? isActive = null
    )
    {
        return await _tradingServerService.GetTradingServers(platform, isActive);
    }

    public async Task UpdateTradingServer(Guid id, string action)
    {
        await _tradingServerService.UpdateTradingServer(id, action);
    }

    public async Task UpdateTradingServer(Guid id, UpdateTradingServerForm form)
    {
        await _tradingServerService.UpdateTradingServer(id, form);
    }

    public async Task CheckServerPerformance()
    {
        var servers = (await _tradingServerService.GetTradingServers(null, true))
            .Where(x => x.AlertsEnabled)
            .ToList();

        var freeMemoryPercentages = new List<(string ServerName, decimal FreeMemoryPercentage)>();
        foreach (var server in servers)
        {
            var performanceInfo = await _tradingServerExternalService.GetPerformanceInfo(server);

            if (performanceInfo is null)
            {
                continue;
            }

            if (performanceInfo.FreeMemoryPercentage <= server.FreeMemoryThreshold)
            {
                freeMemoryPercentages.Add(
                    (
                        server.Name.Replace("Prism_", ""),
                        (decimal)performanceInfo.FreeMemoryPercentage
                    )
                );
            }
        }

        await _tradingServerSlackService.SendMessage(freeMemoryPercentages);
    }
}
