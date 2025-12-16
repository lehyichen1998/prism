using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Services;

public interface ILiquidityService
{
    public Task<Dictionary<LiquidityProvider, List<ABookRecordDto>>> GetABookRecords(
        LiquidityProvider? liquidityProvider = null
    );
    public Task<Dictionary<LiquidityProvider, LiquidityMetricDto>> GetMetrics(
        LiquidityProvider? liquidityProvider = null
    );
}
