using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.FilterSpecifications;

public class LiquiditySymbolMappingFilterSpecification
    : IFilterSpecification<LiquiditySymbolMapping>
{
    public LiquiditySymbolMappingFilterSpecification(
        Expression<Func<LiquiditySymbolMapping, bool>> criteria
    )
    {
        _criteria = criteria;
    }

    public Expression<Func<LiquiditySymbolMapping, bool>> _criteria { get; }

    public static LiquiditySymbolMappingFilterSpecification Provider(LiquidityProvider provider)
    {
        return new LiquiditySymbolMappingFilterSpecification(w => w.Provider == provider);
    }

    public static LiquiditySymbolMappingFilterSpecification Symbol(string symbol)
    {
        return new LiquiditySymbolMappingFilterSpecification(w =>
            EF.Functions.Like(w.Symbol.ToLower(), $"%{symbol.ToLower()}%")
            || EF.Functions.Like(w.ProviderSymbol.ToLower(), $"%{symbol.ToLower()}%")
        );
    }
}
