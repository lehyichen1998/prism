using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;

namespace Blueberry.Prism.Data.Repositories;

public interface IAuditLogRepository
{
    public Task<AuditLog> Add(AuditLog entity);
    public Task<(IEnumerable<AuditLog>, int total)> Filter(
        int take,
        int skip,
        List<IFilterSpecification<AuditLog>>? filters = null
    );
}
