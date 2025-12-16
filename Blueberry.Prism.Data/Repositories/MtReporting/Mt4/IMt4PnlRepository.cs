using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Data.Repositories.MtReporting.Mt4;

public interface IMt4PnlRepository
{
    public Task<List<MtPnl>> GetPnl(string databaseName, DateTime fromTime);
    public Task<List<MtFee>> GetFees(string databaseName);
}
