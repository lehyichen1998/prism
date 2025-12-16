using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Api.Application.Mappings;

public class ReportHistoryProfile : Profile
{
    public ReportHistoryProfile()
    {
        CreateMap<ReportHistory, ReportHistoryDto>();
        CreateMap<AddReportHistoryForm, ReportHistory>();
        CreateMap<UpdateReportHistoryForm, ReportHistory>();
        CreateMap<List<MtFee>, UpdateReportHistoryForm>()
            .ForMember(
                dest => dest.History,
                opt => opt.MapFrom(src => src.ToDictionary(x => x.Login, x => x.Swaps ?? 0))
            );
    }
}
