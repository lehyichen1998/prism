using System.Linq.Expressions;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class TradingServerRepository : ITradingServerRepository
{
    private readonly PrismDbContext _context;

    public TradingServerRepository(PrismDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TradingServer>> Filter(
        Expression<Func<TradingServer, bool>> predicate
    )
    {
        return await _context.TradingServers.Where(predicate).OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<TradingServer?> FindOne(Expression<Func<TradingServer, bool>> predicate)
    {
        return await _context.TradingServers.FirstOrDefaultAsync(predicate);
    }

    public async Task Update(TradingServer entity)
    {
        var rec = await _context.TradingServers.FirstAsync(x => x.Id == entity.Id);

        _context.Entry(rec).CurrentValues.SetValues(entity);

        await _context.SaveChangesAsync();
    }
}
