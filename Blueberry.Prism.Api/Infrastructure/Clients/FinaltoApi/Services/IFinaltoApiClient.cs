namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;

public interface IFinaltoApiClient : IDisposable
{
    Task<ClientPositionInfo> GetClientOpenPosition();
    Task<AccountInfo> GetAccountInfo();
    Task<AccountPositionInfo[]> GetAccountPositionInfo();
    Task<Report> GetReport(DownloadReportRequest request);
}
