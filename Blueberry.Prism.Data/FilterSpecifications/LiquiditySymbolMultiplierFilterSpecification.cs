using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.FilterSpecifications;

public class LiquiditySymbolMultiplierFilterSpecification
    : IFilterSpecification<LiquiditySymbolMultiplier>
{
    public LiquiditySymbolMultiplierFilterSpecification(
        Expression<Func<LiquiditySymbolMultiplier, bool>> criteria
    )
    {
        _criteria = criteria;
    }

    public Expression<Func<LiquiditySymbolMultiplier, bool>> _criteria { get; }

    public static LiquiditySymbolMultiplierFilterSpecification Symbol(string symbol)
    {
        return new LiquiditySymbolMultiplierFilterSpecification(w =>
            EF.Functions.Like(w.Symbol.ToLower(), $"%{symbol.ToLower()}%")
        );
    }
}
