using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Adapters;

public class OneZero26DLiquidityAdapter : ILiquidityABookAdapter, ILiquidityAdapter
{
    private readonly ILogger<OneZero26DLiquidityAdapter> _logger;
    private readonly IOneZero26DApiClient _oneZero26DApiClient;
    private readonly ILiquiditySymbolMappingService _liquiditySymbolMappingService;
    private const string ACCOUNT_ID = "64";

    public OneZero26DLiquidityAdapter(
        ILogger<OneZero26DLiquidityAdapter> logger,
        IOneZero26DApiClient oneZero26DApiClient,
        ILiquiditySymbolMappingService liquiditySymbolMappingService
    )
    {
        _logger = logger;
        _oneZero26DApiClient = oneZero26DApiClient;
        _liquiditySymbolMappingService = liquiditySymbolMappingService;
    }

    public async Task<List<ABookRecordDto>> GetABookRecords()
    {
        var positionsResponse = await GetPositions();

        if (positionsResponse is null)
        {
            return new List<ABookRecordDto>();
        }

        var mappings = await _liquiditySymbolMappingService.GetLiquiditySymbolMappings(
            LiquidityProvider.OneZero26D
        );
        var symbolMappings = mappings.ToDictionary(x => x.ProviderSymbol, x => x.Symbol);

        return positionsResponse
                ?.Data?.Select(position => new ABookRecordDto
                {
                    Symbol = symbolMappings.TryGetValue(position.CoreSymbol, out var mappedSymbol)
                        ? mappedSymbol
                        : position.CoreSymbol.Replace("/", ""),
                    NetPosition = position.Position,
                })
                .ToList() ?? new List<ABookRecordDto>();
    }

    public async Task<LiquidityMetricDto> GetMetrics()
    {
        var metric = new LiquidityMetricDto();
        var marginAccountResponse = await GetMarginAccount();
        if (marginAccountResponse is not null)
        {
            metric.Balance = marginAccountResponse.Balance;
            metric.Margin = marginAccountResponse.Margin;
            metric.MarginUtilization = marginAccountResponse.MarginUtilizationPercentage;
        }

        var positionsResponse = await GetPositions();
        if (positionsResponse is not null)
        {
            var netExposure = positionsResponse.Data.Sum(x =>
                x.MarginRate != 0 ? x.Margin / x.MarginRate : 0
            );
            metric.NetExposure = netExposure;
            metric.NopUtilization = netExposure / ILiquidityAdapter.DefaultNopLimit * 100;
            metric.NopLimit = ILiquidityAdapter.DefaultNopLimit;
            metric.Pnl = positionsResponse.Data.Sum(x => x.FloatingPnLInAccountCurrency);
        }

        if (metric.Balance is not null && metric.Pnl is not null && metric.Margin is not null)
        {
            metric.FreeMoney = metric.Balance + metric.Pnl - metric.Margin;
        }

        return metric;
    }

    private async Task<PositionsResponseDto?> GetPositions()
    {
        var result = await _oneZero26DApiClient.Get($"rest/margin-account/{ACCOUNT_ID}/positions");

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get positions from OneZero 26D because of error: {Trace}",
                content
            );

            return null;
        }

        return await result.Content.ReadFromJsonAsync<PositionsResponseDto>();
    }

    private async Task<MarginAccountResponseDto?> GetMarginAccount()
    {
        var result = await _oneZero26DApiClient.Get($"rest/margin-account/{ACCOUNT_ID}");

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get margin account info from OneZero 26D because of error: {Trace}",
                content
            );

            return null;
        }

        return await result.Content.ReadFromJsonAsync<MarginAccountResponseDto>();
    }
}
