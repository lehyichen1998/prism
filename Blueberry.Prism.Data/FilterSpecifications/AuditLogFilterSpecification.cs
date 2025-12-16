using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Data.FilterSpecifications;

public class AuditLogFilterSpecification : IFilterSpecification<AuditLog>
{
    public AuditLogFilterSpecification(Expression<Func<AuditLog, bool>> criteria)
    {
        _criteria = criteria;
    }

    public Expression<Func<AuditLog, bool>> _criteria { get; }

    public static AuditLogFilterSpecification TargetTypes(IEnumerable<string> targetTypes)
    {
        return new AuditLogFilterSpecification(w =>
            !targetTypes.Any() || targetTypes.Contains(w.TargetType)
        );
    }
}
