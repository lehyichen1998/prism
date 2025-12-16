using Blueberry.Prism.Api.Application.Dtos;

namespace Blueberry.Prism.Api.Application.Services;

public interface ILiquiditySymbolMultiplierService
{
    Task<(IEnumerable<LiquiditySymbolMultiplierDto>, int total)> GetLiquiditySymbolMultipliers(
        int take,
        int skip,
        string? query = null
    );

    Task<IEnumerable<LiquiditySymbolMultiplierDto>> GetLiquiditySymbolMultipliers();
}
