using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquidityService : ILiquidityService
{
    private readonly ILiquidityAdapterResolver _liquidityAdapterResolver;

    private readonly ILogger<LiquidityService> _logger;

    public LiquidityService(
        ILiquidityAdapterResolver liquidityAdapterResolver,
        ILogger<LiquidityService> logger
    )
    {
        _liquidityAdapterResolver = liquidityAdapterResolver;
        _logger = logger;
    }

    public async Task<Dictionary<LiquidityProvider, List<ABookRecordDto>>> GetABookRecords(
        LiquidityProvider? liquidityProvider = null
    )
    {
        var filteredProviders = Constants
            .ACTIVE_LIQUIDITY_PROVIDERS.Where(provider =>
                liquidityProvider is null || provider == liquidityProvider
            )
            .ToList();

        var results = new List<(LiquidityProvider provider, List<ABookRecordDto> records)>();

        foreach (var provider in filteredProviders)
        {
            try
            {
                var liquidityAdapter = _liquidityAdapterResolver.ResolveABook(provider);
                var result = await liquidityAdapter.GetABookRecords();
                results.Add((provider, result));
            }
            catch (Exception e)
            {
                _logger.LogError(
                    "Error getting A-Book records: {Message} {Trace} for provider {Provider}",
                    e.Message,
                    e.StackTrace,
                    provider
                );

                results.Add((provider, new List<ABookRecordDto>()));
            }
        }

        return results.ToDictionary(r => r.provider, r => r.Item2);
    }

    public async Task<Dictionary<LiquidityProvider, LiquidityMetricDto>> GetMetrics(
        LiquidityProvider? liquidityProvider = null
    )
    {
        var tasks = Constants
            .ACTIVE_LIQUIDITY_PROVIDERS.Where(provider => provider == liquidityProvider)
            .Select(async provider =>
            {
                try
                {
                    var liquidityAdapter = _liquidityAdapterResolver.Resolve(provider);
                    var result = await liquidityAdapter.GetMetrics();
                    return (provider, result);
                }
                catch (Exception e)
                {
                    _logger.LogError(
                        "Error getting metrics: {Message} {Trace} for provider {Provider}",
                        e.Message,
                        e.StackTrace,
                        provider
                    );

                    return (provider, new LiquidityMetricDto());
                }
            });

        var results = await Task.WhenAll(tasks);

        return results.ToDictionary(r => r.provider, r => r.Item2);
    }
}
