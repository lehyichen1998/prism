using System.Linq.Expressions;

namespace Blueberry.Prism.Data.FilterSpecifications;

public interface IFilterSpecification<T>
{
    Expression<Func<T, bool>> _criteria { get; }
}
