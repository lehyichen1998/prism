using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Data.Repositories;

public interface IReportHistoryRepository
{
    public Task<ReportHistory?> FindOne(Expression<Func<ReportHistory, bool>> predicate);
    public Task Update(ReportHistory entity);
    public Task<ReportHistory> Add(ReportHistory entity);
}
