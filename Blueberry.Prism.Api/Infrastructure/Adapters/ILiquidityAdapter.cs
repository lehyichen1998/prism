using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Infrastructure.Adapters;

public interface ILiquidityAdapter
{
    public const decimal DefaultNopLimit = 200_000_000m;
    public Task<LiquidityMetricDto> GetMetrics();
}
