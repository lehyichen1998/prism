using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public class AuditLogProfile : Profile
{
    public AuditLogProfile()
    {
        CreateMap<AuditLog, AuditLogDto>()
            .ForMember(x => x.ActionType, from => from.MapFrom(x => x.ActionType.ToString()))
            .IgnoreAllPropertiesWithAnInaccessibleSetter();
    }
}
