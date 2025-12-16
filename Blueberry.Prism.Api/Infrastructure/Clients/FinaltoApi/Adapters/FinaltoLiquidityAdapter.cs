using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Factories;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Adapters;

public class FinaltoLiquidityAdapter : ILiquidityABookAdapter, ILiquidityAdapter
{
    private readonly IFinaltoApiClient _finaltoApiClient;
    private readonly ILiquiditySymbolMappingService _liquiditySymbolMappingService;
    private readonly LiquidityProvider _provider;
    public LiquidityProvider Provider => _provider;

    public FinaltoLiquidityAdapter(
        IFinaltoApiClientFactory finaltoApiClientFactory,
        ILiquiditySymbolMappingService liquiditySymbolMappingService,
        LiquidityProvider provider
    )
    {
        _provider = provider;
        _finaltoApiClient = finaltoApiClientFactory.Create(provider);
        _liquiditySymbolMappingService = liquiditySymbolMappingService;
    }

    public async Task<List<ABookRecordDto>> GetABookRecords()
    {
        var response = await _finaltoApiClient.GetClientOpenPosition();
        var mappings = await _liquiditySymbolMappingService.GetLiquiditySymbolMappings(_provider);
        var symbolMappings = mappings.ToDictionary(x => x.ProviderSymbol, x => x.Symbol);

        return response
            .NetPositions.Select(r => new ABookRecordDto
            {
                Symbol = symbolMappings.TryGetValue(r.InstrumentSymbol, out var mappedSymbol)
                    ? mappedSymbol
                    : r.InstrumentSymbol.Replace("/", ""),
                NetPosition = (decimal)r.NetOpenAmount,
            })
            .ToList();
    }

    public async Task<LiquidityMetricDto> GetMetrics()
    {
        var accountInfo = await _finaltoApiClient.GetAccountInfo();
        var accountPositionInfo = await _finaltoApiClient.GetAccountPositionInfo();
        var balance = accountInfo.Balance;
        var metric = new LiquidityMetricDto { Balance = balance };

        if (accountPositionInfo.Length == 0)
        {
            return metric;
        }

        var accountPosition = accountPositionInfo[0];
        decimal netExposure = (decimal)accountPosition.Exposure;
        decimal nopUtilization = netExposure / ILiquidityAdapter.DefaultNopLimit * 100;
        decimal margin = (decimal)accountPosition.MarginRequirement;
        decimal marginUtilization = margin / (decimal)accountPosition.Equity * 100;
        decimal pnl = (decimal)accountPosition.OpenPL;

        return new LiquidityMetricDto
        {
            Balance = accountInfo.Balance,
            NetExposure = netExposure,
            NopLimit = ILiquidityAdapter.DefaultNopLimit,
            NopUtilization = nopUtilization,
            Margin = margin,
            MarginUtilization = marginUtilization,
            Pnl = pnl,
            FreeMoney = balance + pnl - margin,
        };
    }
}
