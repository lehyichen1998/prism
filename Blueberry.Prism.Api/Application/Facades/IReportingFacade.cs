using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Facades;

public interface IReportingFacade
{
    public Task<string> BuildEodReport(
        DateTime fromTime,
        DateTime toTime,
        LiquidityProvider? liquidityProvider = null,
        string? currentFile = null
    );
    public Task<string> BuildChargesReport(DateTime fromTime, string? currentFile = null);
    public Task<byte[]> DownloadReport(string fileId);
    public Task CreateScopeMarketsHistory(ScopeMarketsEodReportDto report);
}
