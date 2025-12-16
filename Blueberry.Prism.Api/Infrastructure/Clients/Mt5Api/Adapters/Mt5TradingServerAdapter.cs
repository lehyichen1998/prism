using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Factories;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;

public class Mt5TradingServerAdapter : ITradingServerAdapter
{
    private readonly IMt5ManagerFactory _mt5ManagerFactory;

    public Mt5TradingServerAdapter(IMt5ManagerFactory mt5ManagerFactory)
    {
        _mt5ManagerFactory = mt5ManagerFactory;
    }

    public async Task<TradingServerPerformanceInfoDto> GetPerformanceInfo(string serverName)
    {
        using var mt5Manager = _mt5ManagerFactory.Initialise();
        await mt5Manager.AdminConnect(serverName);
        var mt5Client = mt5Manager.AdminClient;

        var server = mt5Client.NetServerCreate();
        var result = mt5Client.NetServerGet(1, server);
        var freeMemory = (double)server.MemoryFree();
        var totalMemory = (double)server.MemoryTotal();

        return new TradingServerPerformanceInfoDto
        {
            FreeMemoryPercentage = freeMemory / totalMemory * 100,
        };
    }
}
