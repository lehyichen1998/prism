using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities.MtReporting;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingPriceProfile : Profile
{
    public TradingPriceProfile()
    {
        CreateMap<MtPrice, TradingPriceDto>().ReverseMap();
    }
}
