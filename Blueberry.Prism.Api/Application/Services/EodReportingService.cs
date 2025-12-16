using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Utils;
using Blueberry.Prism.Api.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Enums;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Blueberry.Prism.Api.Application.Services;

public class EodReportingService : IEodReportingService
{
    private readonly IReportingAdapterResolver _reportingAdapterResolver;
    private readonly ILogger<EodReportingService> _logger;

    private static readonly Dictionary<
        (int row, int offset, LiquidityProvider? liquidityProvider),
        string
    > EOD_REPORT_ROWS =
        new()
        {
            [(4, 0, null)] = "Equity",
            [(5, 0, null)] = "Balance",
            [(6, 0, null)] = "Equity Day Change",
            [(7, 0, null)] = "Balance Day Change",
            [(8, 0, null)] = "Trade P/L",
            [(11, 1, null)] = "Dividend",
            [(12, 1, null)] = "Rollover",
            [(13, 1, null)] = "Financing",
            [(14, 1, null)] = "Commission",
            [(15, 1, LiquidityProvider.OneZero26D)] = "Currency Conversion",
            [(16, 1, LiquidityProvider.OneZero26D)] = "Impact of FX",
            [(15, 1, LiquidityProvider.Lmax)] = "Market Data Fees",
            [(16, 1, LiquidityProvider.Lmax)] = "API Fees",
            [(17, 0, null)] = "Net P/L",
            [(18, 0, null)] = "Margin Used",
            [(19, 0, null)] = "Margin",
        };

    private static readonly Dictionary<string, Func<EodReportDto?, decimal?>> EOD_REPORT_VALUE_MAP =
        new()
        {
            ["Equity"] = r => r?.Equity,
            ["Balance"] = r => r?.Balance,
            ["Equity Day Change"] = r => r?.EquityDayChange,
            ["Balance Day Change"] = r => r?.BalanceDayChange,
            ["Trade P/L"] = r => r?.TradePL,
            ["Dividend"] = r => r?.Dividends,
            ["Rollover"] = r => r?.Rollover,
            ["Financing"] = r => r?.Financing,
            ["Commission"] = r => r?.Commission,
            ["Market Data Fees"] = r => r?.AdhocFees1,
            ["API Fees"] = r => r?.AdhocFees2,
            ["Currency Conversion"] = r => r?.AdhocFees1,
            ["Impact of FX"] = r => r?.AdhocFees2,
            ["Net P/L"] = r => r?.NetPL,
            ["Margin Used"] = r => r?.MarginUsed,
            ["Margin"] = r => r?.Margin,
        };

    private static readonly Dictionary<string, string> CHARGES_TOTAL_MAPPING =
        new()
        {
            ["Equity Day Change"] = "F",
            ["Trade P/L"] = "C",
            ["Commission"] = "I",
            ["Financing"] = "J",
        };

    private static readonly Dictionary<
        string,
        Action<EodReportDto, decimal>
    > EOD_REPORT_SETTER_MAP =
        new()
        {
            ["Equity"] = (r, v) => r.Equity = v,
            ["Balance"] = (r, v) => r.Balance = v,
            ["Equity Day Change"] = (r, v) => r.EquityDayChange = v,
            ["Balance Day Change"] = (r, v) => r.BalanceDayChange = v,
            ["Trade P/L"] = (r, v) => r.TradePL = v,
            ["Dividend"] = (r, v) => r.Dividends = v,
            ["Rollover"] = (r, v) => r.Rollover = v,
            ["Financing"] = (r, v) => r.Financing = v,
            ["Commission"] = (r, v) => r.Commission = v,
            ["Market Data Fees"] = (r, v) => r.AdhocFees1 = v,
            ["API Fees"] = (r, v) => r.AdhocFees2 = v,
            ["Currency Conversion"] = (r, v) => r.AdhocFees1 = v,
            ["Impact of FX"] = (r, v) => r.AdhocFees2 = v,
            ["Net P/L"] = (r, v) => r.NetPL = v,
            ["Margin Used"] = (r, v) => r.MarginUsed = v,
            ["Margin"] = (r, v) => r.Margin = v,
        };

    public EodReportingService(
        IReportingAdapterResolver reportingAdapterResolver,
        ILogger<EodReportingService> logger
    )
    {
        _reportingAdapterResolver = reportingAdapterResolver;
        _logger = logger;
    }

    public async Task<Dictionary<LiquidityProvider, EodReportDto?>> GetReport(
        DateTime fromTime,
        DateTime toTime,
        LiquidityProvider? liquidityProvider = null
    )
    {
        var filteredProviders = Constants
            .ACTIVE_REPORTING_LIQUIDITY_PROVIDERS.Where(provider =>
                liquidityProvider is null || provider == liquidityProvider
            )
            .ToList();

        var results = new List<(LiquidityProvider provider, EodReportDto? report)>();

        foreach (var provider in filteredProviders)
        {
            var reportingAdapter = _reportingAdapterResolver.Resolve(provider);

            try
            {
                var result = await reportingAdapter.GetEodReport(fromTime, toTime);

                results.Add((provider, result));
            }
            catch (Exception e)
            {
                _logger.LogError(
                    "Error getting eod report: {Message} {Trace}",
                    e.Message,
                    e.StackTrace
                );
            }
        }

        return results.ToDictionary(r => r.provider, r => r.report);
    }

    public void BuildExisting(
        ExcelWorksheet worksheet,
        Dictionary<LiquidityProvider, EodReportDto?> reports
    )
    {
        if (worksheet.Name != EodReportConstants.WORKSHEET_NAME)
        {
            return;
        }

        var totalColumns = worksheet.Dimension?.Columns ?? 0;
        var currentLpCount = (totalColumns - 4) / 4;

        for (int lpIndex = 0; lpIndex < currentLpCount; lpIndex++)
        {
            var startColumn = (lpIndex * 4) + 1;
            var valueColumn = startColumn + 3;

            var lpName = worksheet.Cells[2, startColumn].Value?.ToString();
            if (
                string.IsNullOrEmpty(lpName)
                || !Enum.TryParse<LiquidityProvider>(lpName, out var currentLp)
            )
            {
                continue;
            }

            if (reports.Any(r => r.Key == currentLp))
            {
                continue;
            }

            var report = new EodReportDto();

            foreach (var ((row, _, _), label) in EOD_REPORT_ROWS)
            {
                var cell = worksheet.Cells[row, valueColumn];
                if (cell.Value == null)
                    continue;

                var value = cell.GetValue<decimal>();
                EOD_REPORT_SETTER_MAP[label](report, value);
            }

            reports.Add(currentLp, report);
        }
    }

    public void WriteReport(
        ExcelPackage package,
        ExcelWorksheet worksheet,
        Dictionary<LiquidityProvider, EodReportDto?> reports
    )
    {
        var lpCount = reports.Count;
        WriteMainHeader(worksheet, lpCount);
        WriteReportData(worksheet, reports);
        WriteTotalData(worksheet, lpCount);
        WriteTotalChargesData(package, worksheet, lpCount);
    }

    private void WriteMainHeader(ExcelWorksheet worksheet, int lpCount)
    {
        worksheet.Cells[1, 1].Value = "Liquidity Provider";
        var headerCell = worksheet.Cells[1, 1, 1, 4 * lpCount];
        headerCell.Merge = true;
        ExcelHelpers.ApplyCellStyle(
            headerCell,
            new Utils.ExcelStyle
            {
                FontColor = (156, 87, 0),
                BackgroundColor = (255, 235, 156),
                IsBold = true,
                BottomBorderStyle = ExcelBorderStyle.Thin,
            }
        );
    }

    private void WriteReportData(
        ExcelWorksheet worksheet,
        Dictionary<LiquidityProvider, EodReportDto?> reports
    )
    {
        foreach (var (report, index) in reports.Select((r, i) => (r, i)))
        {
            var column = (index * EodReportConstants.COLUMNS_PER_LP) + 1;
            var amountColumn = column + 3;
            var lpKey = report.Key;

            WriteLPHeaderRow(worksheet, column, amountColumn, lpKey.ToString());

            worksheet.Cells[9, column].Value = "Withdrawal";
            worksheet.Cells[10, column].Value = "Fees";

            foreach (var ((row, offset, lp), label) in EOD_REPORT_ROWS)
            {
                if (lp is not null && lpKey != lp)
                {
                    continue;
                }

                WriteAmountRow(
                    worksheet,
                    row,
                    column + offset,
                    amountColumn,
                    label,
                    EOD_REPORT_VALUE_MAP[label](report.Value)
                );
            }

            var lastRowCells = worksheet.Cells[20, column, 20, amountColumn];
            var lastColumnCells = worksheet.Cells[2, amountColumn, 20, amountColumn];
            lastRowCells.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            lastColumnCells.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }
    }

    private void WriteTotalData(ExcelWorksheet worksheet, int lpCount)
    {
        var totalStartColumn = (lpCount * EodReportConstants.COLUMNS_PER_LP) + 1;
        var totalEndColumn = totalStartColumn + 3;

        WriteLPHeaderRow(
            worksheet,
            totalStartColumn,
            totalEndColumn,
            "Total for LP Margin Account",
            (156, 87, 0),
            (255, 255, 255)
        );

        foreach (var ((row, offset, _), label) in EOD_REPORT_ROWS)
        {
            var ranges = string.Join(
                ",",
                Enumerable
                    .Range(0, lpCount)
                    .Select(i =>
                        $"{GetExcelColumnName((i + 1) * EodReportConstants.COLUMNS_PER_LP)}{row}"
                    )
            );

            worksheet.Cells[row, totalStartColumn + offset].Value = label;
            var valueCell = worksheet.Cells[row, totalEndColumn];
            valueCell.Formula = $"=SUM({ranges})";
            valueCell.Style.Numberformat.Format = ExcelConstants.AMOUNT_FORMAT;
            valueCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.General;
        }

        worksheet
            .Cells[2, totalStartColumn, 20, totalEndColumn]
            .Style.Border.BorderAround(ExcelBorderStyle.Thick);
    }

    private void WriteTotalChargesData(ExcelPackage package, ExcelWorksheet worksheet, int lpCount)
    {
        var totalStartColumn = (lpCount * EodReportConstants.COLUMNS_PER_LP) + 5;
        var totalEndColumn = totalStartColumn + 3;

        WriteLPHeaderRow(
            worksheet,
            totalStartColumn,
            totalEndColumn,
            "Total for A Book Account",
            (251, 226, 213),
            (156, 87, 0)
        );

        var chargesWorksheet = package.Workbook.Worksheets.FirstOrDefault(w => w.Name == "Charges");
        int totalRows = chargesWorksheet?.Dimension?.Rows ?? 0;

        foreach (var ((row, offset, _), label) in EOD_REPORT_ROWS)
        {
            worksheet.Cells[row, totalStartColumn + offset].Value = label;
            var valueCell = worksheet.Cells[row, totalEndColumn];

            valueCell.Style.Numberformat.Format = ExcelConstants.AMOUNT_FORMAT;
            valueCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.General;
            if (chargesWorksheet is null)
            {
                valueCell.Value = 0;
                continue;
            }

            if (CHARGES_TOTAL_MAPPING.TryGetValue(label, out var column))
            {
                valueCell.Formula = $"=SUM('{chargesWorksheet.Name}'!${column}:${column})";
            }

            if (label == "Net P/L")
            {
                var columnName = GetExcelColumnName(totalEndColumn);
                valueCell.Formula = $"={columnName}8 + SUM({columnName}11:{columnName}16)";
            }
        }

        worksheet
            .Cells[2, totalStartColumn, 20, totalEndColumn]
            .Style.Border.BorderAround(ExcelBorderStyle.Thick);
    }

    private string GetExcelColumnName(int columnNumber)
    {
        string columnName = "";
        while (columnNumber > 0)
        {
            int remainder = (columnNumber - 1) % 26;
            columnName = Convert.ToChar('A' + remainder) + columnName;
            columnNumber = (columnNumber - 1) / 26;
        }
        return columnName;
    }

    private void WriteLPHeaderRow(
        ExcelWorksheet worksheet,
        int column,
        int endColumn,
        string text,
        (int r, int g, int b) backgroundColor = default,
        (int r, int g, int b) color = default
    )
    {
        var (br, bg, bb) =
            backgroundColor == default ? EodReportConstants.DEFAULT_HEADER_BG : backgroundColor;
        var (r, g, b) = color == default ? EodReportConstants.DEFAULT_TEXT_COLOR : color;
        var headerCell = worksheet.Cells[2, column, 2, endColumn];
        headerCell.Value = text;
        headerCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        headerCell.Style.Font.Bold = true;
        headerCell.Merge = true;
        headerCell.Style.Font.Color.SetColor(1, r, g, b);
        headerCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        headerCell.Style.Fill.BackgroundColor.SetColor(1, br, bg, bb);
    }

    private void WriteAmountRow(
        ExcelWorksheet worksheet,
        int row,
        int labelColumn,
        int valueColumn,
        string label,
        decimal? value
    )
    {
        worksheet.Cells[row, labelColumn].Value = label;

        if (value is null || value == 0)
        {
            return;
        }

        var valueCell = worksheet.Cells[row, valueColumn];
        valueCell.Value = value;
        valueCell.Style.Numberformat.Format = ExcelConstants.AMOUNT_FORMAT;
        valueCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.General;
    }
}

public static class EodReportConstants
{
    public const string WORKSHEET_NAME = "Summary";
    public const int COLUMNS_PER_LP = 4;
    public static readonly (int r, int g, int b) DEFAULT_HEADER_BG = (219, 233, 247);
    public static readonly (int r, int g, int b) DEFAULT_TEXT_COLOR = (0, 0, 0);
}
