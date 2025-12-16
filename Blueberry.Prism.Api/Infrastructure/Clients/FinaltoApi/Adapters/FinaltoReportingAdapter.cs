using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Factories;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;
using Blueberry.Prism.Data.Enums;
using OfficeOpenXml;

namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Adapters;

public class FinaltoReportingAdapter : IReportingAdapter
{
    private readonly IFinaltoApiClient _finaltoApiClient;
    private readonly IMapper _mapper;
    private readonly LiquidityProvider _provider = LiquidityProvider.FinaltoAu;
    private readonly HashSet<string> _targetFields = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        "Opening Balance",
        "Dividends",
        "Fees",
        "Financing",
        "Trade P/L",
        "Rollover",
        "P/L",
        "Closing Balance",
        "Used for margin (account)",
        "Open P/L",
        "Equity",
        "Deposit",
        "Withdrawal",
    };
    private readonly Dictionary<string, string> _fieldMappings = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        { "Opening Balance", "OpeningBalance" },
        { "Dividends", "Dividends" },
        { "Fees", "Fees" },
        { "Financing", "Financing" },
        { "Trade P/L", "TradePL" },
        { "Rollover", "Rollover" },
        { "P/L", "PnL" },
        { "Closing Balance", "ClosingBalance" },
        { "Used for margin (account)", "MarginUsed" },
        { "Open P/L", "OpenPnL" },
        { "Equity", "Equity" },
        { "Deposit", "Deposit" },
        { "Withdrawal", "Withdrawal" },
    };

    public FinaltoReportingAdapter(IFinaltoApiClientFactory finaltoApiClientFactory, IMapper mapper)
    {
        _finaltoApiClient = finaltoApiClientFactory.Create(_provider);
        _mapper = mapper;
    }

    public async Task<EodReportDto?> GetEodReport(DateTime fromTime, DateTime toTime)
    {
        var report = await _finaltoApiClient.GetReport(
            new DownloadReportRequest
            {
                StartDate = fromTime,
                EndDate = toTime,
                ReportMask = ReportType.Summary,
            }
        );

        var activitiesSummary = new ActivitiesSummaryReportDto();
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using (var stream = new MemoryStream(report.Bytes))
        using (var package = new ExcelPackage(stream))
        {
            var worksheet = package.Workbook.Worksheets[0];
            var rowCount = worksheet.Dimension.Rows;
            for (int row = 1; row <= rowCount; row++)
            {
                string? fieldName = worksheet.Cells[row, 1].Text?.Trim();
                if (!string.IsNullOrEmpty(fieldName) && _targetFields.Contains(fieldName))
                {
                    string dtoPropertyName = _fieldMappings[fieldName];
                    string? valueStr = worksheet.Cells[row, 2].Text?.Trim();

                    if (decimal.TryParse(valueStr, out decimal value))
                    {
                        var property = typeof(ActivitiesSummaryReportDto).GetProperty(
                            dtoPropertyName
                        );
                        property?.SetValue(activitiesSummary, value);
                    }
                }
            }
        }

        var eod = _mapper.Map<EodReportDto>(activitiesSummary);
        eod.NetPL =
            (eod.TradePL ?? 0)
            + (eod.Dividends ?? 0)
            + (eod.Rollover ?? 0)
            + (eod.Financing ?? 0)
            + (eod.Commission ?? 0)
            + (eod.AdhocFees1 ?? 0)
            + (eod.AdhocFees2 ?? 0);
        eod.Margin = (eod.Balance ?? 0) + (eod.MarginUsed ?? 0);
        return eod;
    }
}
