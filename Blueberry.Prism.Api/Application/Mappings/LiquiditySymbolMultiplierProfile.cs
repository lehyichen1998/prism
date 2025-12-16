using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquiditySymbolMultiplierProfile : Profile
{
    public LiquiditySymbolMultiplierProfile()
    {
        CreateMap<LiquiditySymbolMultiplier, LiquiditySymbolMultiplierDto>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter();
    }
}
