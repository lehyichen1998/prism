using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;

namespace Blueberry.Prism.Data.Repositories;

public interface ILiquiditySymbolMappingRepository
{
    public Task<(IEnumerable<LiquiditySymbolMapping>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<LiquiditySymbolMapping>>? filters = null
    );
    public Task<IEnumerable<LiquiditySymbolMapping>> Filter(
        Expression<Func<LiquiditySymbolMapping, bool>> predicate
    );
    public Task<LiquiditySymbolMapping?> FindOne(
        Expression<Func<LiquiditySymbolMapping, bool>> predicate
    );
    public Task Update(LiquiditySymbolMapping entity);
    public Task<LiquiditySymbolMapping> Add(LiquiditySymbolMapping entity);
}
