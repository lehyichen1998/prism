using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingServerProfile : Profile
{
    public TradingServerProfile()
    {
        CreateMap<TradingServer, TradingServerDto>().IgnoreAllPropertiesWithAnInaccessibleSetter();
        CreateMap<UpdateTradingServerForm, TradingServer>()
            .IgnoreAllPropertiesWithAnInaccessibleSetter();
    }
}
