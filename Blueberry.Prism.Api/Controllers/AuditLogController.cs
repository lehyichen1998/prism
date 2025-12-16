using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blueberry.Prism.Api.Controllers
{
    [ApiController]
    [Route("audit-logs")]
    [Authorize]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> Get(
            [FromQuery] int take = 10,
            [FromQuery] int skip = 0,
            [FromQuery] string[]? targetTypes = null
        )
        {
            var (logs, total) = await _auditLogService.GetAuditLogs(take, skip, targetTypes);

            var paginatedResponse = new PaginatedResponseDto<AuditLogDto>
            {
                data = logs,
                total = total,
            };

            return Ok(paginatedResponse);
        }
    }
}
