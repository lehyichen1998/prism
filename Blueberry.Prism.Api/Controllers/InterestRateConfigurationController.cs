using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("interest-rates")]
    [Authorize]
    public class InterestRateConfigurationController : ControllerBase
    {
        private readonly IInterestRateConfigurationService _service;
        private readonly ILogger<InterestRateConfigurationController> _logger;

        public InterestRateConfigurationController(IInterestRateConfigurationService service, ILogger<InterestRateConfigurationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "interest:view")]
        public async Task<ActionResult<InterestRateConfiguration>> GetById(Guid id)
        {
            var config = await _service.GetById(id);
            if (config == null)
                return NotFound();
            return Ok(config);
        }

        [HttpGet]
        [Authorize(Policy = "interest:view")]
        public async Task<ActionResult<IEnumerable<InterestRateConfiguration>>> GetAll([FromQuery] bool includeExpired = false)
        {
            IEnumerable<InterestRateConfiguration> configs;
            if (includeExpired) configs = await _service.GetAll();
            else configs = await _service.GetAllActive();
            return Ok(configs);
        }

        [HttpGet("spread-group/{spreadGroup}")]
        [Authorize(Policy = "interest:view")]
        public async Task<ActionResult<IEnumerable<InterestRateConfiguration>>> GetBySpreadGroup(string spreadGroup, [FromQuery] bool includeExpired = false)
        {
            var configs = await _service.GetBySpreadGroup(spreadGroup, includeExpired);
            return Ok(configs);
        }

        [HttpPost]
        [Authorize(Policy = "interest:add")]
        public async Task<ActionResult<InterestRateConfiguration>> Create([FromBody] InterestRateConfiguration configuration)
        {
            try
            {
                var result = await _service.Create(configuration);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error creating interest rate configuration");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "interest:add")]
        public async Task<ActionResult<InterestRateConfiguration>> Update(Guid id, [FromBody] InterestRateConfiguration configuration)
        {
            if (id != configuration.Id)
                return BadRequest("ID mismatch");

            try
            {
                var result = await _service.Update(configuration);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error updating interest rate configuration");
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "interest:delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.Delete(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
} 