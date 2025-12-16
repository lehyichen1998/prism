using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Webscraper.Services;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Adapters;

public class IsamReportingAdapter : IReportingAdapter
{
    private readonly IWebscraperClient _webscraperClient;
    private readonly ILogger<IsamReportingAdapter> _logger;

    public IsamReportingAdapter(
        IWebscraperClient webscraperClient,
        ILogger<IsamReportingAdapter> logger
    )
    {
        _webscraperClient = webscraperClient;
        _logger = logger;
    }

    public async Task<EodReportDto?> GetEodReport(DateTime fromTime, DateTime toTime)
    {
        var response = await _webscraperClient.Post(
            "/",
            new
            {
                provider = LiquidityProvider.Isam.ToString(),
                fromDate = fromTime.ToString("yyyy-MM-dd"),
                toDate = toTime.ToString("yyyy-MM-dd"),
            }
        );
        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();

            _logger.LogError(
                "Could not get eod report from ISAM because of error: {Trace}",
                content
            );

            return null;
        }

        var eod = await response.Content.ReadFromJsonAsync<EodReportDto>();
        if (eod is null)
        {
            return null;
        }

        eod.NetPL =
            (eod.TradePL ?? 0)
            + (eod.Dividends ?? 0)
            + (eod.Rollover ?? 0)
            + (eod.Financing ?? 0)
            + (eod.Commission ?? 0);
        eod.Margin = (eod.MarginUsed ?? 0) + (eod.Balance ?? 0);

        return eod;
    }
}
