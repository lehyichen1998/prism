using Blueberry.Prism.Api.Application.Facades;
using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Dtos;
using Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;
using Blueberry.Prism.Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("reports")]
    public class ReportController : ControllerBase
    {
        private readonly IReportingFacade _reportingFacade;

        public ReportController(IReportingFacade reportingFacade)
        {
            _reportingFacade = reportingFacade;
        }

        [HttpGet("eod")]
        [Authorize(Policy = "reports:eod:view")]
        public async Task<ActionResult<string>> BuildEodReport(
            [FromQuery] string fromTime,
            [FromQuery] string toTime,
            [FromQuery] LiquidityProvider? liquidityProvider,
            [FromQuery] string? currentFile
        )
        {
            if (
                !DateTime.TryParseExact(
                    fromTime,
                    "yyyy-MM-dd",
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime parsedFromTime
                )
                || !DateTime.TryParseExact(
                    toTime,
                    "yyyy-MM-dd",
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime parsedToTime
                )
            )
            {
                return BadRequest("Invalid date format. Use yyyy-MM-dd.");
            }

            var result = await _reportingFacade.BuildEodReport(
                parsedFromTime,
                parsedToTime,
                liquidityProvider,
                currentFile
            );
            return Ok(result);
        }

        [HttpGet("charges")]
        [Authorize(Policy = "reports:eod:view")]
        public async Task<ActionResult<string>> BuildChargesReport(
            [FromQuery] string fromTime,
            [FromQuery] string? currentFile
        )
        {
            if (
                !DateTime.TryParseExact(
                    fromTime,
                    "yyyy-MM-dd",
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime parsedFromTime
                )
            )
            {
                return BadRequest("Invalid date format. Use yyyy-MM-dd.");
            }

            var result = await _reportingFacade.BuildChargesReport(parsedFromTime, currentFile);
            return Ok(result);
        }

        [HttpGet("download")]
        [Authorize(Policy = "reports:eod:view")]
        public async Task<ActionResult<string>> DownloadReport([FromQuery] string fileId)
        {
            var result = await _reportingFacade.DownloadReport(fileId);

            return File(
                result,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{DateTime.UtcNow:yyyyMMdd_hhmm}.xlsx"
            );
        }

        [HttpPost("scope-markets-history")]
        [UseBlueberryWebhookVerification]
        public async Task<ActionResult> CreateScopeMarketsHistory(
            [FromBody] ScopeMarketsEodReportDto report
        )
        {
            await _reportingFacade.CreateScopeMarketsHistory(report);
            return NoContent();
        }
    }
}
