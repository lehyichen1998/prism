using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Utils;
using Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Services;
using Blueberry.Prism.Data.Entities.MtReporting;
using OfficeOpenXml;

namespace Blueberry.Prism.Api.Application.Services;

public class ChargesReportingService : IChargesReportingService
{
    private readonly IMtReportingChargesService _chargesService;
    private readonly ILogger<ChargesReportingService> _logger;
    private static readonly Dictionary<
        ChargesReportType,
        (string Header, int StartCol, int EndCol)
    > REPORT_LAYOUTS =
        new()
        {
            [ChargesReportType.Today] = ("Today", 1, 10),
            [ChargesReportType.LastDay] = ("Last Day", 13, 21),
            [ChargesReportType.Fees] = ("Fees", 26, 31),
        };

    private static readonly Dictionary<
        string,
        Func<MtPnl, List<MtFee>?, ReportHistoryDto?, object?>
    > CHARGES_REPORT_VALUE_MAP =
        new()
        {
            ["Server"] = (r, fees, swapHistory) => r.Server,
            ["Login"] = (r, fees, swapHistory) => r.Login,
            ["Total Daily Pnl"] = (r, fees, swapHistory) => r.TotalDailyPnl,
            ["Realized Pnl"] = (r, fees, swapHistory) => r.RealizedPnl,
            ["Floating Change"] = (r, fees, swapHistory) => r.FloatingChange,
            ["Equity Change"] = (r, fees, swapHistory) => r.EquityChange,
            ["Net Positions"] = (r, fees, swapHistory) =>
                fees?.Find(f => f.Login == r.Login)?.NetPositions ?? 0,
            ["Swaps"] = (r, fees, swapHistory) => fees?.Find(f => f.Login == r.Login)?.Swaps ?? 0,
            ["Commission"] = (r, fees, swapHistory) =>
                fees?.Find(f => f.Login == r.Login)?.Commission ?? 0,
            ["Swaps Change"] = (r, fees, swapHistory) =>
                swapHistory is null
                || !swapHistory.History.TryGetValue(r.Login.ToString(), out var swapAmount)
                    ? null
                    : (fees?.Find(f => f.Login == r.Login)?.Swaps ?? 0) - swapAmount,
        };

    private static readonly Dictionary<string, Func<MtFee, object?>> FEES_REPORT_VALUE_MAP =
        new()
        {
            ["Server"] = r => r.Server,
            ["Login"] = r => r.Login,
            ["Net Positions"] = r => r.NetPositions,
            ["Swaps"] = r => r.Swaps,
            ["Commission"] = r => r.Commission,
            ["Dividend"] = r => r.Dividend,
        };

    public ChargesReportingService(
        IMtReportingChargesService chargesService,
        ILogger<ChargesReportingService> logger
    )
    {
        _chargesService = chargesService;
        _logger = logger;
    }

    public async Task<List<MtPnl>> GetPnlReport(DateTime fromTime)
    {
        var pnl = await _chargesService.GetPnl(fromTime);
        return pnl;
    }

    public async Task<List<MtFee>> GetFeesReport()
    {
        var fees = await _chargesService.GetFees();
        return fees;
    }

    public void WriteReport<T>(
        ExcelWorksheet worksheet,
        List<T> data,
        ChargesReportType type,
        List<MtFee>? fees = null,
        ReportHistoryDto? swapHistory = null
    )
    {
        var layout = REPORT_LAYOUTS[type];
        ClearColumns(worksheet, layout.StartCol, layout.EndCol);
        WriteHeaders(worksheet, type, layout.Header);
        WriteReportData(worksheet, data, type, fees, swapHistory);

        if (type == ChargesReportType.Today)
        {
            layout = REPORT_LAYOUTS[ChargesReportType.LastDay];
            ClearColumns(worksheet, layout.StartCol, layout.EndCol);
            WriteHeaders(worksheet, ChargesReportType.LastDay, layout.Header);
        }
    }

    private void WriteHeaders(ExcelWorksheet worksheet, ChargesReportType type, string header)
    {
        var layout = REPORT_LAYOUTS[type];
        WriteTitleRow(worksheet, header, layout.StartCol, layout.EndCol);
        WriteColumnHeaders(worksheet, type, layout.StartCol);
    }

    private void WriteTitleRow(ExcelWorksheet worksheet, string header, int startCol, int endCol)
    {
        worksheet.Cells[1, startCol].Value = header;
        var titleCell = worksheet.Cells[1, startCol, 1, endCol];
        titleCell.Merge = true;

        ExcelHelpers.ApplyCellStyle(
            titleCell,
            new ExcelStyle
            {
                FontColor = (89, 89, 89),
                BackgroundColor = (208, 208, 208),
                IsBold = true,
            }
        );
    }

    private void WriteColumnHeaders(ExcelWorksheet worksheet, ChargesReportType type, int startCol)
    {
        if (type == ChargesReportType.Fees)
        {
            foreach (var (key, index) in FEES_REPORT_VALUE_MAP.Select((item, i) => (item.Key, i)))
            {
                WriteHeaderCell(worksheet, key, startCol + index);
            }

            return;
        }

        foreach (var (key, index) in CHARGES_REPORT_VALUE_MAP.Select((item, i) => (item.Key, i)))
        {
            if (key == "Swaps Change" && type == ChargesReportType.LastDay)
            {
                continue;
            }

            WriteHeaderCell(worksheet, key, startCol + index);
        }
    }

    private static void WriteHeaderCell(ExcelWorksheet worksheet, string headerText, int column)
    {
        var headerCell = worksheet.Cells[2, column];
        headerCell.Value = headerText;
        ExcelHelpers.ApplyCellStyle(
            headerCell,
            new ExcelStyle
            {
                FontColor = (255, 255, 255),
                BackgroundColor = (102, 102, 153),
                IsBold = true,
            }
        );
    }

    private void WriteReportData<T>(
        ExcelWorksheet worksheet,
        List<T> data,
        ChargesReportType type,
        List<MtFee>? mtFees,
        ReportHistoryDto? swapHistory
    )
    {
        var layout = REPORT_LAYOUTS[type];
        for (int rowIndex = 0; rowIndex < data.Count; rowIndex++)
        {
            var actualRow = 3 + rowIndex;
            if (type == ChargesReportType.Fees)
            {
                var item = data[rowIndex] as MtFee;
                for (int colIndex = 0; colIndex < FEES_REPORT_VALUE_MAP.Count; colIndex++)
                {
                    var (key, valueSelector) = FEES_REPORT_VALUE_MAP.ElementAt(colIndex);
                    WriteCell(
                        worksheet,
                        actualRow,
                        colIndex + layout.StartCol,
                        valueSelector(item!)
                    );
                }
            }
            else
            {
                var item = data[rowIndex] as MtPnl;
                for (int colIndex = 0; colIndex < CHARGES_REPORT_VALUE_MAP.Count; colIndex++)
                {
                    var (key, valueSelector) = CHARGES_REPORT_VALUE_MAP.ElementAt(colIndex);
                    WriteCell(
                        worksheet,
                        actualRow,
                        colIndex + layout.StartCol,
                        valueSelector(item!, mtFees, swapHistory)
                    );
                }
            }
        }
    }

    private void ClearColumns(ExcelWorksheet worksheet, int startCol, int endCol)
    {
        if (worksheet.Dimension == null)
            return;

        for (var col = startCol; col <= endCol; col++)
        {
            var range = worksheet.Cells[
                worksheet.Dimension.Start.Row,
                col,
                worksheet.Dimension.End.Row,
                col
            ];
            range.Clear();
        }
    }

    private void WriteCell(ExcelWorksheet worksheet, int row, int valueColumn, object? value)
    {
        ExcelHelpers.WriteCell(worksheet, row, valueColumn, value);
    }
}

public enum ChargesReportType
{
    Today,
    LastDay,
    Fees,
}
