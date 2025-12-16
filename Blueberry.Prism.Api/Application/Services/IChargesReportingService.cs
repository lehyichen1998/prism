using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities.MtReporting;
using OfficeOpenXml;

namespace Blueberry.Prism.Api.Application.Services;

public interface IChargesReportingService
{
    public Task<List<MtPnl>> GetPnlReport(DateTime fromTime);
    public Task<List<MtFee>> GetFeesReport();
    public void WriteReport<T>(
        ExcelWorksheet worksheet,
        List<T> data,
        ChargesReportType type,
        List<MtFee>? fees = null,
        ReportHistoryDto? swapHistory = null
    );
}
