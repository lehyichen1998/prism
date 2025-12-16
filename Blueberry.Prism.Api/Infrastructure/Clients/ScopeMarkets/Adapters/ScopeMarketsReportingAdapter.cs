using System.Text.Json;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Adapters;

public class ScopeMarketsReportingAdapter : IReportingAdapter
{
    private readonly ILogger<ScopeMarketsReportingAdapter> _logger;
    private readonly IReportHistoryService _reportHistoryService;

    public ScopeMarketsReportingAdapter(
        ILogger<ScopeMarketsReportingAdapter> logger,
        IReportHistoryService reportHistoryService
    )
    {
        _logger = logger;
        _reportHistoryService = reportHistoryService;
    }

    public async Task<EodReportDto?> GetEodReport(DateTime fromTime, DateTime toTime)
    {
        var reportHistory = await _reportHistoryService.GetReportHistory(
            DateOnly.FromDateTime(fromTime),
            ReportHistoryType.ScopeMarketsEodReport
        );

        if (reportHistory is null)
        {
            return null;
        }

        var eod = JsonSerializer.Deserialize<EodReportDto>(
            JsonSerializer.Serialize(reportHistory.History)
        );

        if (eod is null)
        {
            return null;
        }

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
