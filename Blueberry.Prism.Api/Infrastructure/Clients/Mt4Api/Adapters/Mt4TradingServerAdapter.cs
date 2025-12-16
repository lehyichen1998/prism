using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Services;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Adapters;

public class Mt4TradingServerAdapter : ITradingServerAdapter
{
    private readonly ILogger<Mt4TradingServerAdapter> _logger;

    private readonly IMt4ApiClient _mt4ApiClient;
    private const double DEFAULT_TOTAL_MEMORY = 4 * 1024 * 1024;

    public Mt4TradingServerAdapter(
        ILogger<Mt4TradingServerAdapter> logger,
        IMt4ApiClient mt4ApiClient
    )
    {
        _logger = logger;
        _mt4ApiClient = mt4ApiClient;
    }

    public async Task<TradingServerPerformanceInfoDto?> GetPerformanceInfo(string serverName)
    {
        var result = await _mt4ApiClient.Get($"/server/{serverName}/performance-info");

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get performance info for server {Server} because of error: {Trace}",
                serverName,
                content
            );

            return null;
        }

        var performanceInfoResponse =
            await result.Content.ReadFromJsonAsync<PerformanceInfoResponseDto>();

        if (performanceInfoResponse is null)
        {
            return null;
        }

        return new TradingServerPerformanceInfoDto
        {
            FreeMemoryPercentage = performanceInfoResponse.FreeMemory / DEFAULT_TOTAL_MEMORY * 100,
        };
    }
}
