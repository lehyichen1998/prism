using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquiditySymbolMappingProfile : Profile
{
    public LiquiditySymbolMappingProfile()
    {
        CreateMap<LiquiditySymbolMapping, LiquiditySymbolMappingDto>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter();
        CreateMap<UpdateLiquiditySymbolMappingForm, LiquiditySymbolMapping>();
        CreateMap<AddLiquiditySymbolMappingForm, LiquiditySymbolMapping>();
    }
}
