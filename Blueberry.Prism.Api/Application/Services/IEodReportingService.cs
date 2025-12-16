using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;
using OfficeOpenXml;

namespace Blueberry.Prism.Api.Application.Services;

public interface IEodReportingService
{
    public Task<Dictionary<LiquidityProvider, EodReportDto?>> GetReport(
        DateTime fromTime,
        DateTime toTime,
        LiquidityProvider? liquidityProvider = null
    );
    public void BuildExisting(
        ExcelWorksheet worksheet,
        Dictionary<LiquidityProvider, EodReportDto?> reports
    );
    public void WriteReport(
        ExcelPackage package,
        ExcelWorksheet worksheet,
        Dictionary<LiquidityProvider, EodReportDto?> reports
    );
}
