using System.Linq.Expressions;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Data.Repositories;

public interface ITradingServerRepository
{
    public Task<IEnumerable<TradingServer>> Filter(Expression<Func<TradingServer, bool>> predicate);
    public Task<TradingServer?> FindOne(Expression<Func<TradingServer, bool>> predicate);
    public Task Update(TradingServer entity);
}
