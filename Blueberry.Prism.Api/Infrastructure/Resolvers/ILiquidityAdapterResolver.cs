using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public interface ILiquidityAdapterResolver
{
    public ILiquidityABookAdapter ResolveABook(LiquidityProvider liquidityProvider);
    public ILiquidityAdapter Resolve(LiquidityProvider liquidityProvider);
}
