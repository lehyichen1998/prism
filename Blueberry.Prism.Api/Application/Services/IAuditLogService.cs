using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public interface IAuditLogService
{
    public Task<(IEnumerable<AuditLogDto>, int total)> GetAuditLogs(
        int? take = 10,
        int? skip = 0,
        string[]? targetTypes = null
    );
    public Task Log(AuditLog auditLog);
}
