using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public interface IReportingAdapterResolver
{
    public IReportingAdapter Resolve(LiquidityProvider liquidityProvider);
}
