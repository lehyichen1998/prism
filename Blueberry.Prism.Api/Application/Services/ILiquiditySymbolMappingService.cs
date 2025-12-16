using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Services;

public interface ILiquiditySymbolMappingService
{
    Task<(IEnumerable<LiquiditySymbolMappingDto>, int total)> GetLiquiditySymbolMappings(
        int take,
        int skip,
        LiquidityProvider? provider = null,
        string? query = null
    );
    Task<IEnumerable<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappings(
        LiquidityProvider? provider = null
    );
    Task<IEnumerable<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappingsFromSymbol(
        string symbol
    );
    Task UpdateLiquiditySymbolMapping(Guid id, UpdateLiquiditySymbolMappingForm form);
    Task<LiquiditySymbolMappingDto> CreateLiquiditySymbolMapping(
        AddLiquiditySymbolMappingForm form
    );
}
