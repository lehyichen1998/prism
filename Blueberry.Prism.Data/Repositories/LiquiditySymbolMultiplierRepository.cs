using System.Linq.Expressions;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class LiquiditySymbolMultiplierRepository : ILiquiditySymbolMultiplierRepository
{
    private readonly PrismDbContext _context;

    public LiquiditySymbolMultiplierRepository(PrismDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<LiquiditySymbolMultiplier>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<LiquiditySymbolMultiplier>>? filters = null
    )
    {
        var query = _context.LiquiditySymbolMultipliers.AsQueryable();

        if (filters != null && filters.Any())
            foreach (var filter in filters)
                query = query.Where(filter._criteria);

        var total = query.Count();
        query = query.OrderBy(x => x.Symbol).Skip(skip).Take(take);
        var items = await query.ToListAsync();

        return (items, total);
    }

    public async Task<IEnumerable<LiquiditySymbolMultiplier>> Filter(
        Expression<Func<LiquiditySymbolMultiplier, bool>> predicate
    )
    {
        return await _context
            .LiquiditySymbolMultipliers.Where(predicate)
            .OrderBy(x => x.Symbol)
            .ToListAsync();
    }

    public async Task<LiquiditySymbolMultiplier?> FindOne(
        Expression<Func<LiquiditySymbolMultiplier, bool>> predicate
    )
    {
        return await _context.LiquiditySymbolMultipliers.FirstOrDefaultAsync(predicate);
    }

    public async Task Update(LiquiditySymbolMultiplier entity)
    {
        var rec = await _context.LiquiditySymbolMultipliers.FirstAsync(x => x.Id == entity.Id);

        _context.Entry(rec).CurrentValues.SetValues(entity);

        await _context.SaveChangesAsync();
    }
}
