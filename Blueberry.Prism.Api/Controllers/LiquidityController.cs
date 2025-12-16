using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Facades;
using Blueberry.Prism.Api.Application.Filters;
using Blueberry.Prism.Api.Infrastructure.Webhooks.BlueberryWebhook;
using Blueberry.Prism.Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("liquidities")]
    public class LiquidityController : ControllerBase
    {
        private readonly ILiquidityFacade _liquidityFacade;

        public LiquidityController(ILiquidityFacade liquidityFacade)
        {
            _liquidityFacade = liquidityFacade;
        }

        [HttpGet("a-book-records")]
        [Authorize(Policy = "liquidities:dashboard:view")]
        public async Task<
            ActionResult<Dictionary<LiquidityProvider, List<ABookRecordDto>>>
        > GetABookRecords(LiquidityProvider liquidityProvider)
        {
            var result = await _liquidityFacade.GetABookRecords(liquidityProvider);
            return Ok(result);
        }

        [HttpGet("metrics")]
        [Authorize(Policy = "liquidities:dashboard:view")]
        public async Task<
            ActionResult<Dictionary<LiquidityProvider, LiquidityMetricDto>>
        > GetMetrics(LiquidityProvider liquidityProvider)
        {
            var result = await _liquidityFacade.GetMetrics(liquidityProvider);
            return Ok(result);
        }

        [HttpGet("symbol-mappings")]
        [Authorize(Policy = "liquidities:symbolMappings:view")]
        public async Task<
            ActionResult<IEnumerable<LiquiditySymbolMappingDto>>
        > GetLiquiditySymbolMappings(
            [FromQuery] int take = 10,
            [FromQuery] int skip = 0,
            [FromQuery] LiquidityProvider? provider = null,
            [FromQuery] string? query = null
        )
        {
            var result = await _liquidityFacade.GetLiquiditySymbolMappings(
                take,
                skip,
                provider,
                query
            );
            return Ok(result);
        }

        [HttpPatch("symbol-mappings/{id:Guid}")]
        [Authorize(Policy = "liquidities:symbolMappings:update")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult> UpdateLiquiditySymbolMapping(
            Guid id,
            [FromBody] UpdateLiquiditySymbolMappingForm form
        )
        {
            await _liquidityFacade.UpdateLiquiditySymbolMapping(id, form);
            return NoContent();
        }

        [HttpPost("symbol-mappings")]
        [Authorize(Policy = "liquidities:symbolMappings:create")]
        [ServiceFilter(typeof(AuditLogFilter))]
        public async Task<ActionResult<LiquiditySymbolMappingDto>> CreateLiquiditySymbolMapping(
            [FromBody] AddLiquiditySymbolMappingForm form
        )
        {
            var result = await _liquidityFacade.CreateLiquiditySymbolMapping(form);
            return Ok(result);
        }

        [HttpGet("symbol-multipliers")]
        [Authorize(Policy = "liquidities:symbolMultipliers:view")]
        public async Task<
            ActionResult<PaginatedResponseDto<LiquiditySymbolMultiplierDto>>
        > GetLiquiditySymbolMultipliers(
            [FromQuery] int take = 10,
            [FromQuery] int skip = 0,
            [FromQuery] string? query = null
        )
        {
            var result = await _liquidityFacade.GetLiquiditySymbolMultipliers(take, skip, query);
            return Ok(result);
        }

        [HttpGet("check-trade-breaks")]
        [UseBlueberryWebhookVerification]
        public async Task<ActionResult> CheckTradeBreaks()
        {
            await _liquidityFacade.CheckTradeBreak();
            return NoContent();
        }
    }
}
