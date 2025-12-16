using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

public interface IMt5PnlRepository
{
    public Task<List<MtPnl>> GetPnl(string databaseName, DateTime fromTime);
    public Task<List<MtFee>> GetFees(string databaseName);
}
