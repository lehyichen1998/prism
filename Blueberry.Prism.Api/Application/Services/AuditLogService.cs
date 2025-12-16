using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IMapper _mapper;
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IMapper mapper, IAuditLogRepository auditLogRepository)
    {
        _mapper = mapper;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<(IEnumerable<AuditLogDto>, int total)> GetAuditLogs(
        int? take = 10,
        int? skip = 0,
        string[]? targetTypes = null
    )
    {
        var filters = new List<IFilterSpecification<AuditLog>>();

        if (targetTypes?.Length > 0)
            filters.Add(AuditLogFilterSpecification.TargetTypes(targetTypes));

        var (result, total) = await _auditLogRepository.Filter(take!.Value, skip!.Value, filters);

        return (_mapper.Map<List<AuditLogDto>>(result), total);
    }

    public async Task Log(AuditLog auditLog)
    {
        await _auditLogRepository.Add(auditLog);
    }
}
