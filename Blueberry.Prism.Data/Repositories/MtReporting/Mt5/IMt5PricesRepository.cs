using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

public interface IMt5PricesRepository
{
    public Task<List<MtPrice>> ExecuteSQL(string databaseName, string sql);
}
