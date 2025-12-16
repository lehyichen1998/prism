using System.Linq.Expressions;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class ReportHistoryRepository : IReportHistoryRepository
{
    private readonly PrismDbContext _context;

    public ReportHistoryRepository(PrismDbContext context)
    {
        _context = context;
    }

    public async Task<ReportHistory?> FindOne(Expression<Func<ReportHistory, bool>> predicate)
    {
        return await _context.ReportHistories.FirstOrDefaultAsync(predicate);
    }

    public async Task Update(ReportHistory entity)
    {
        var rec = await _context.ReportHistories.FirstAsync(x =>
            x.Date == entity.Date && x.ReportType == entity.ReportType
        );

        _context.Entry(rec).CurrentValues.SetValues(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<ReportHistory> Add(ReportHistory entity)
    {
        _context.Add(entity);
        await _context.SaveChangesAsync();

        return entity;
    }
}
