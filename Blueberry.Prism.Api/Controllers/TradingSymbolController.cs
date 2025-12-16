using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Filters;
using Blueberry.Prism.Api.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("trading-symbols")]
    [Authorize]
    public class TradingSymbolController : ControllerBase
    {
        private readonly ITradingSymbolService _tradingSymbolService;

        public TradingSymbolController(ITradingSymbolService tradingSymbolService)
        {
            _tradingSymbolService = tradingSymbolService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TradingSymbolDto>>> Get()
        {
            var symbols = await _tradingSymbolService.GetTradingSymbols();
            return Ok(symbols);
        }

        [HttpGet("securities")]
        public async Task<ActionResult<IEnumerable<TradingSymbolSecurityDto>>> GetSecurities()
        {
            var symbols = await _tradingSymbolService.GetSecurities();
            return Ok(symbols);
        }

        [HttpPost("swap")]
        [Authorize(Policy = "tradingSymbols:swaps:update")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult> UpdateSwap([FromBody] UpdateSwapForm form)
        {
            await _tradingSymbolService.UpdateSwap(form);
            return NoContent();
        }

        [HttpPost("holiday")]
        [Authorize(Policy = "tradingSymbols:holidaySetup:update")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult> CreateHoliday([FromBody] CreateHolidayForm form)
        {
            await _tradingSymbolService.CreateHoliday(form);
            return NoContent();
        }

        [HttpPost("sessions")]
        [Authorize(Policy = "tradingSymbols:sessions:update")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult> UpdateSessions([FromBody] UpdateSessionForm form)
        {
            await _tradingSymbolService.UpdateSessions(form);
            return NoContent();
        }
    }
}
