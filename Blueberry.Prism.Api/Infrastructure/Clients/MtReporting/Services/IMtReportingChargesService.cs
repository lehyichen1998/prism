using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Services;

public interface IMtReportingChargesService
{
    public Task<List<MtPnl>> GetPnl(DateTime fromTime);
    public Task<List<MtFee>> GetFees();
}
