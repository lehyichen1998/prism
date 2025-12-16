using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Adapters;

public class IsamLiquidityAdapter : ILiquidityABookAdapter, ILiquidityAdapter
{
    private readonly ILogger<IsamLiquidityAdapter> _logger;
    private readonly IIsamApiClient _isamApiClient;
    private readonly ILiquiditySymbolMappingService _liquiditySymbolMappingService;

    public IsamLiquidityAdapter(
        ILogger<IsamLiquidityAdapter> logger,
        IIsamApiClient isamApiClient,
        ILiquiditySymbolMappingService liquiditySymbolMappingService
    )
    {
        _logger = logger;
        _isamApiClient = isamApiClient;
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
            LiquidityProvider.Isam
        );
        var symbolMappings = mappings.ToDictionary(x => x.ProviderSymbol, x => x.Symbol);
        return positionsResponse
                ?.Select(position => new ABookRecordDto
                {
                    Symbol = symbolMappings.TryGetValue(position.Instrument, out var mappedSymbol)
                        ? mappedSymbol
                        : position.Instrument.Replace("/", ""),
                    NetPosition = position.BaseQuantity,
                })
                .ToList() ?? new List<ABookRecordDto>();
    }

    public async Task<LiquidityMetricDto> GetMetrics()
    {
        var metric = new LiquidityMetricDto();

        var balances = await GetBalances();

        if (balances.Count > 0)
        {
            metric.Balance = balances[0].Balance;
        }

        var positions = await GetPositions();
        if (positions is not null)
        {
            metric.Pnl = positions.Sum(x => x.UnrealisedPnlUsd);
        }

        var riskSnapshots = await GetRiskSnapshots();
        if (riskSnapshots.Count > 0)
        {
            metric.NetExposure = riskSnapshots[0].Nop;
            metric.NopLimit = riskSnapshots[0].NopLimit;
            metric.NopUtilization = riskSnapshots[0].NopUtilisation * 100;
            metric.Margin = riskSnapshots[0].Requirement;
            metric.MarginUtilization = riskSnapshots[0].MarginUtilisation * 100;
        }

        if (metric.Balance is not null && metric.Pnl is not null && metric.Margin is not null)
        {
            metric.FreeMoney = metric.Balance + metric.Pnl - metric.Margin;
        }

        return metric;
    }

    private async Task<List<RiskSnapshotResponseDto>> GetRiskSnapshots()
    {
        var result = await _isamApiClient.Get("risk/positions");
        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get risk snapshot from ISAM because of error: {Trace}",
                content
            );

            return new List<RiskSnapshotResponseDto>();
        }

        var response = await result.Content.ReadFromJsonAsync<List<RiskSnapshotResponseDto>>();

        return response ?? new List<RiskSnapshotResponseDto>();
    }

    private async Task<List<PositionsResponseDto>?> GetPositions()
    {
        var result = await _isamApiClient.Get("positions");
        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get positions from ISAM because of error: {Trace}",
                content
            );

            return null;
        }

        var response = await result.Content.ReadFromJsonAsync<List<PositionsResponseDto>>();

        return response;
    }

    private async Task<List<BalancesResponseDto>> GetBalances()
    {
        var result = await _isamApiClient.Get(
            $"balances?date={DateTime.Now.AddDays(-1):yyyy-MM-dd}&accountNo=BLB001"
        );

        if (!result.IsSuccessStatusCode)
        {
            var content = await result.Content.ReadAsStringAsync();

            _logger.LogError("Could not get balances from ISAM because of error: {Trace}", content);

            return new List<BalancesResponseDto>();
        }

        var balancesResponse = await result.Content.ReadFromJsonAsync<List<BalancesResponseDto>>();

        return balancesResponse ?? new List<BalancesResponseDto>();
    }
}
