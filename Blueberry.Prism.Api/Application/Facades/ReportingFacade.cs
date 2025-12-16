using System.Text.Json;
using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Dtos;
using Blueberry.Prism.Data.Enums;
using OfficeOpenXml;

namespace Blueberry.Prism.Api.Application.Facades;

public class ReportingFacade : IReportingFacade
{
    private readonly IEodReportingService _eodReportingService;
    private readonly IChargesReportingService _chargesReportingService;
    private readonly IReportHistoryService _reportHistoryService;
    private readonly ILogger<ReportingFacade> _logger;
    private readonly IMapper _mapper;

    public ReportingFacade(
        IEodReportingService eodReportingService,
        IChargesReportingService chargesReportingService,
        IReportHistoryService reportHistoryService,
        ILogger<ReportingFacade> logger,
        IMapper mapper
    )
    {
        _eodReportingService = eodReportingService;
        _chargesReportingService = chargesReportingService;
        _reportHistoryService = reportHistoryService;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<string> BuildEodReport(
        DateTime fromTime,
        DateTime toTime,
        LiquidityProvider? liquidityProvider = null,
        string? currentFile = null
    )
    {
        var reports = await _eodReportingService.GetReport(fromTime, toTime, liquidityProvider);
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        var fileInfo = CreateFile(currentFile);
        if (!reports.Any())
        {
            return fileInfo.Name;
        }

        try
        {
            using var package = new ExcelPackage(fileInfo);
            var summaryWorksheet = package.Workbook.Worksheets.FirstOrDefault(w =>
                w.Name == EodReportConstants.WORKSHEET_NAME
            );
            if (summaryWorksheet != null)
            {
                _eodReportingService.BuildExisting(summaryWorksheet, reports);

                package.Workbook.Worksheets.Delete(EodReportConstants.WORKSHEET_NAME);
            }

            var worksheet = package.Workbook.Worksheets.Add(EodReportConstants.WORKSHEET_NAME);
            package.Workbook.Worksheets.MoveToStart(worksheet.Name);
            _eodReportingService.WriteReport(package, worksheet, reports);

            worksheet.Calculate();
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            package.SaveAs(fileInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building report");
            throw;
        }

        return fileInfo.Name;
    }

    public async Task<string> BuildChargesReport(DateTime fromTime, string? currentFile = null)
    {
        var offset = fromTime.DayOfWeek == DayOfWeek.Monday ? 3 : 1;
        var yesterday = fromTime.AddDays(-offset);

        var fees = await _chargesReportingService.GetFeesReport();
        var todayPnl = await _chargesReportingService.GetPnlReport(fromTime);
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        if (fees.Any())
        {
            var swapForm = _mapper.Map<UpdateReportHistoryForm>(fees);
            await _reportHistoryService.UpsertReportHistory(
                DateOnly.FromDateTime(fromTime),
                swapForm,
                ReportHistoryType.SwapHistory
            );
        }

        var fileInfo = CreateFile(currentFile);
        if (!todayPnl.Any())
        {
            return fileInfo.Name;
        }

        try
        {
            using var package = new ExcelPackage(fileInfo);
            var worksheet =
                package.Workbook.Worksheets.FirstOrDefault(w => w.Name == "Charges")
                ?? package.Workbook.Worksheets.Add("Charges");
            _chargesReportingService.WriteReport(worksheet, fees, ChargesReportType.Fees);
            var swapHistory = await _reportHistoryService.GetReportHistory(
                DateOnly.FromDateTime(yesterday),
                ReportHistoryType.SwapHistory
            );
            _chargesReportingService.WriteReport(
                worksheet,
                todayPnl,
                ChargesReportType.Today,
                fees,
                swapHistory
            );

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            package.SaveAs(fileInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building report");
            throw;
        }

        return fileInfo.Name;
    }

    public async Task<byte[]> DownloadReport(string fileId)
    {
        var fileInfo = new FileInfo(Path.Combine("Reports", fileId));
        if (!fileInfo.Exists)
        {
            throw new ArgumentException("File not found");
        }

        var bytes = await File.ReadAllBytesAsync(fileInfo.FullName);
        File.Delete(fileInfo.FullName);
        return bytes;
    }

    public async Task CreateScopeMarketsHistory(ScopeMarketsEodReportDto report)
    {
        if (
            !DateTime.TryParseExact(
                report.Date,
                "yyyy-MM-dd",
                null,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate
            )
        )
        {
            return;
        }

        var eodReport = _mapper.Map<EodReportDto>(report);
        var eodJson = JsonSerializer.Serialize(eodReport);
        var eodDictionary = JsonSerializer.Deserialize<Dictionary<string, decimal>>(eodJson);

        if (eodDictionary is not null)
        {
            await _reportHistoryService.UpsertReportHistory(
                DateOnly.FromDateTime(parsedDate),
                new UpdateReportHistoryForm { History = eodDictionary },
                ReportHistoryType.ScopeMarketsEodReport
            );
        }
    }

    private FileInfo CreateFile(string? currentFile)
    {
        var fileInfo =
            currentFile != null
                ? new FileInfo(Path.Combine("Reports", currentFile))
                : new FileInfo(Path.Combine("Reports", $"{Guid.NewGuid()}.xlsx"));

        if (!fileInfo.Directory!.Exists)
        {
            fileInfo.Directory.Create();
        }

        if (!fileInfo.Exists)
        {
            using (var fs = fileInfo.Create())
            {
                fs.Close();
            }
        }

        if (fileInfo is null)
        {
            throw new Exception("Could not build report. File was not created.");
        }

        return fileInfo;
    }
}
