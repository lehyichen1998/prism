using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt4;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

namespace Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Adapters;

public class MtReportingLiquidityAdapter : ILiquidityABookAdapter
{
    private readonly IMt4PositionsRepository _mt4PositionsRepository;
    private readonly IMt5PositionsRepository _mt5PositionsRepository;
    private readonly ILiquiditySymbolMultiplierService _liquiditySymbolMultiplierService;

    public MtReportingLiquidityAdapter(
        IMt4PositionsRepository mt4PositionsRepository,
        IMt5PositionsRepository mt5PositionsRepository,
        ILiquiditySymbolMultiplierService liquiditySymbolMultiplierService
    )
    {
        _mt4PositionsRepository = mt4PositionsRepository;
        _mt5PositionsRepository = mt5PositionsRepository;
        _liquiditySymbolMultiplierService = liquiditySymbolMultiplierService;
    }

    public async Task<List<ABookRecordDto>> GetABookRecords()
    {
        var mt4Databases = new List<(string, string)>
        {
            ("MT4", "mt4live-bb"),
            ("MT4", "mt4live2-bb"),
            ("MT5", "mt5live-bb"),
            ("MT5", "mt5live2-bb"),
        };
        var tasks = mt4Databases.Select(
            async (databaseInfo) =>
            {
                var (platform, database) = databaseInfo;

                try
                {
                    if (platform == "MT4")
                    {
                        var positions = await _mt4PositionsRepository.GetNetPositions(database);
                        return positions;
                    }
                    else
                    {
                        var positions = await _mt5PositionsRepository.GetNetPositions(database);
                        return positions;
                    }
                }
                catch (Exception e)
                {
                    return Enumerable.Empty<MtPosition>();
                }
            }
        );

        var results = await Task.WhenAll(tasks);
        var multipliers = await _liquiditySymbolMultiplierService.GetLiquiditySymbolMultipliers();
        var mappings = multipliers.ToDictionary(x => x.Symbol, x => x.Multiplier);

        return results
            .SelectMany(positions => positions)
            .GroupBy(position => position.Symbol)
            .Select(group => new ABookRecordDto
            {
                Symbol = group.Key,
                NetPosition =
                    group.Sum(p => p.NetPosition ?? 0)
                    * (mappings.TryGetValue(group.Key, out decimal multiplier) ? multiplier : 1m),
            })
            .ToList();
    }
}
