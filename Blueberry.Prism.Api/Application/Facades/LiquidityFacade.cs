using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Facades;

public class LiquidityFacade : ILiquidityFacade
{
    private readonly ILiquidityService _liquidityService;
    private readonly ILiquiditySymbolMappingService _liquiditySymbolMappingService;
    private readonly ILiquiditySymbolMultiplierService _liquiditySymbolMultiplierService;
    private readonly ILiquiditySlackService _liquiditySlackService;
    private readonly ILogger<LiquidityFacade> _logger;

    public LiquidityFacade(
        ILiquidityService liquidityService,
        ILiquiditySymbolMappingService liquiditySymbolMappingService,
        ILiquiditySymbolMultiplierService liquiditySymbolMultiplierService,
        ILiquiditySlackService liquiditySlackService,
        ILogger<LiquidityFacade> logger
    )
    {
        _liquidityService = liquidityService;
        _liquiditySymbolMappingService = liquiditySymbolMappingService;
        _liquiditySymbolMultiplierService = liquiditySymbolMultiplierService;
        _liquiditySlackService = liquiditySlackService;
        _logger = logger;
    }

    public async Task<Dictionary<LiquidityProvider, List<ABookRecordDto>>> GetABookRecords(
        LiquidityProvider? liquidityProvider = null
    )
    {
        var result = await _liquidityService.GetABookRecords(liquidityProvider);
        return result;
    }

    public async Task<Dictionary<LiquidityProvider, LiquidityMetricDto>> GetMetrics(
        LiquidityProvider? liquidityProvider = null
    )
    {
        var result = await _liquidityService.GetMetrics(liquidityProvider);
        return result;
    }

    public async Task<PaginatedResponseDto<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappings(
        int take,
        int skip,
        LiquidityProvider? provider = null,
        string? query = null
    )
    {
        var (result, total) = await _liquiditySymbolMappingService.GetLiquiditySymbolMappings(
            take,
            skip,
            provider,
            query
        );

        var paginatedResponse = new PaginatedResponseDto<LiquiditySymbolMappingDto>
        {
            data = result,
            total = total,
        };

        return paginatedResponse;
    }

    public async Task UpdateLiquiditySymbolMapping(Guid id, UpdateLiquiditySymbolMappingForm form)
    {
        await _liquiditySymbolMappingService.UpdateLiquiditySymbolMapping(id, form);
    }

    public async Task<LiquiditySymbolMappingDto> CreateLiquiditySymbolMapping(
        AddLiquiditySymbolMappingForm form
    )
    {
        return await _liquiditySymbolMappingService.CreateLiquiditySymbolMapping(form);
    }

    public async Task<
        PaginatedResponseDto<LiquiditySymbolMultiplierDto>
    > GetLiquiditySymbolMultipliers(int take, int skip, string? query = null)
    {
        var (result, total) = await _liquiditySymbolMultiplierService.GetLiquiditySymbolMultipliers(
            take,
            skip,
            query
        );

        var paginatedResponse = new PaginatedResponseDto<LiquiditySymbolMultiplierDto>
        {
            data = result,
            total = total,
        };

        return paginatedResponse;
    }

    public async Task CheckTradeBreak()
    {
        var result = await _liquidityService.GetABookRecords();
        var lpProviders = Constants.EXTERNAL_LIQUIDITY_PROVIDERS;
        var lpsWithoutRecords = result
            .Where(records => lpProviders.Contains(records.Key) && !records.Value.Any())
            .Select(records => records.Key)
            .ToList();

        if (lpsWithoutRecords.Any())
        {
            _logger.LogError(
                "Trade break check failed because of providers without records: {Lps}",
                lpsWithoutRecords
            );

            return;
        }

        var symbols = result
            .Values.SelectMany(records => records)
            .Select(record => record.Symbol)
            .Distinct();

        var breaks = new List<(string Symbol, decimal Difference)>();

        foreach (var symbol in symbols)
        {
            var mappings =
                await _liquiditySymbolMappingService.GetLiquiditySymbolMappingsFromSymbol(symbol);

            if (mappings.Any(m => !m.AlertsEnabled))
            {
                continue;
            }

            var totalLpPosition = lpProviders
                .Where(result.ContainsKey)
                .Sum(provider =>
                    result[provider].FirstOrDefault(r => r.Symbol == symbol)?.NetPosition ?? 0m
                );

            var blueberryPosition =
                result
                    .GetValueOrDefault(LiquidityProvider.Blueberry)
                    ?.FirstOrDefault(r => r.Symbol == symbol)
                    ?.NetPosition ?? 0m;

            var difference = Math.Abs(totalLpPosition - blueberryPosition);
            if (difference >= 0.01m)
            {
                breaks.Add((symbol, difference));
            }
        }

        await _liquiditySlackService.SendMessage(breaks);
    }
}
