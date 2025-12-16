using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Filters;
using Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("trading-servers")]
    public class TradingServerController : ControllerBase
    {
        private readonly ITradingServerFacade _tradingServerFacade;

        public TradingServerController(ITradingServerFacade tradingServerFacade)
        {
            _tradingServerFacade = tradingServerFacade;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TradingServerDto>>> Get()
        {
            var servers = await _tradingServerFacade.GetTradingServers();
            return Ok(servers);
        }

        [HttpPatch("{id:Guid}/enable")]
        [Authorize(Policy = "tradingServers:update")]
        public async Task<ActionResult> Enable(Guid id)
        {
            await _tradingServerFacade.UpdateTradingServer(id, "enable");
            return NoContent();
        }

        [HttpPatch("{id:Guid}/disable")]
        [Authorize(Policy = "tradingServers:update")]
        public async Task<ActionResult> Disable(Guid id)
        {
            await _tradingServerFacade.UpdateTradingServer(id, "disable");
            return NoContent();
        }

        [HttpPatch("{id:Guid}")]
        [Authorize(Policy = "tradingServers:update")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateTradingServerForm form)
        {
            await _tradingServerFacade.UpdateTradingServer(id, form);
            return NoContent();
        }

        [HttpGet("check-server-performance")]
        [UseBlueberryWebhookVerification]
        public async Task<ActionResult> CheckServerPerformance()
        {
            await _tradingServerFacade.CheckServerPerformance();
            return NoContent();
        }
    }
}
