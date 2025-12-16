using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;

namespace Blueberry.Prism.Data.Repositories;

public interface ILiquiditySymbolMultiplierRepository
{
    public Task<(IEnumerable<LiquiditySymbolMultiplier>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<LiquiditySymbolMultiplier>>? filters = null
    );
    public Task<IEnumerable<LiquiditySymbolMultiplier>> Filter(
        Expression<Func<LiquiditySymbolMultiplier, bool>> predicate
    );
    public Task<LiquiditySymbolMultiplier?> FindOne(
        Expression<Func<LiquiditySymbolMultiplier, bool>> predicate
    );
    public Task Update(LiquiditySymbolMultiplier entity);
}
