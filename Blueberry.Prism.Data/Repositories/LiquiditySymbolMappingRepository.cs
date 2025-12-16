using System.Linq.Expressions;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class LiquiditySymbolMappingRepository : ILiquiditySymbolMappingRepository
{
    private readonly PrismDbContext _context;

    public LiquiditySymbolMappingRepository(PrismDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<LiquiditySymbolMapping>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<LiquiditySymbolMapping>>? filters = null
    )
    {
        var query = _context.LiquiditySymbolMappings.AsQueryable();

        if (filters != null && filters.Any())
            foreach (var filter in filters)
                query = query.Where(filter._criteria);

        var total = query.Count();
        query = query.OrderBy(x => x.Provider).ThenBy(x => x.Symbol).Skip(skip).Take(take);
        var items = await query.ToListAsync();

        return (items, total);
    }

    public async Task<IEnumerable<LiquiditySymbolMapping>> Filter(
        Expression<Func<LiquiditySymbolMapping, bool>> predicate
    )
    {
        return await _context
            .LiquiditySymbolMappings.Where(predicate)
            .OrderBy(x => x.Provider)
            .ThenBy(x => x.Symbol)
            .ToListAsync();
    }

    public async Task<LiquiditySymbolMapping?> FindOne(
        Expression<Func<LiquiditySymbolMapping, bool>> predicate
    )
    {
        return await _context.LiquiditySymbolMappings.FirstOrDefaultAsync(predicate);
    }

    public async Task Update(LiquiditySymbolMapping entity)
    {
        var rec = await _context.LiquiditySymbolMappings.FirstAsync(x => x.Id == entity.Id);

        _context.Entry(rec).CurrentValues.SetValues(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<LiquiditySymbolMapping> Add(LiquiditySymbolMapping entity)
    {
        _context.Add(entity);
        await _context.SaveChangesAsync();

        return entity;
    }
}
