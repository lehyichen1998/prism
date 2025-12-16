using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application.Facades;

public interface ILiquidityFacade
{
    public Task<Dictionary<LiquidityProvider, List<ABookRecordDto>>> GetABookRecords(
        LiquidityProvider? liquidityProvider = null
    );
    public Task<Dictionary<LiquidityProvider, LiquidityMetricDto>> GetMetrics(
        LiquidityProvider? liquidityProvider = null
    );
    public Task<PaginatedResponseDto<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappings(
        int take,
        int skip,
        LiquidityProvider? provider = null,
        string? query = null
    );
    public Task UpdateLiquiditySymbolMapping(Guid id, UpdateLiquiditySymbolMappingForm form);
    public Task<LiquiditySymbolMappingDto> CreateLiquiditySymbolMapping(
        AddLiquiditySymbolMappingForm form
    );
    public Task<PaginatedResponseDto<LiquiditySymbolMultiplierDto>> GetLiquiditySymbolMultipliers(
        int take,
        int skip,
        string? query = null
    );
    public Task CheckTradeBreak();
}
