using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly PrismDbContext _dbContext;

    public AuditLogRepository(PrismDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AuditLog> Add(AuditLog entity)
    {
        _dbContext.Add(entity);

        await _dbContext.SaveChangesAsync();

        return entity;
    }

    public async Task<(IEnumerable<AuditLog>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<AuditLog>>? filters = null
    )
    {
        var query = _dbContext.AuditLogs.OrderByDescending(x => x.Timestamp).AsQueryable();

        if (filters != null && filters.Any())
            foreach (var filter in filters)
                query = query.Where(filter._criteria);

        var total = query.Count();
        query = query.Skip(skip).Take(take);
        var items = await query.ToListAsync();

        return (items, total);
    }
}
