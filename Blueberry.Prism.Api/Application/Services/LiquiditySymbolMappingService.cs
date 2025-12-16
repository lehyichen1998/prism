using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Enums;
using Blueberry.Prism.Data.FilterSpecifications;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquiditySymbolMappingService : ILiquiditySymbolMappingService
{
    private readonly IMapper _mapper;
    private readonly ILiquiditySymbolMappingRepository _liquiditySymbolMappingRepository;

    public LiquiditySymbolMappingService(
        IMapper mapper,
        ILiquiditySymbolMappingRepository liquiditySymbolMappingRepository
    )
    {
        _mapper = mapper;
        _liquiditySymbolMappingRepository = liquiditySymbolMappingRepository;
    }

    public async Task<(
        IEnumerable<LiquiditySymbolMappingDto>,
        int total
    )> GetLiquiditySymbolMappings(
        int take,
        int skip,
        LiquidityProvider? provider = null,
        string? query = null
    )
    {
        var filters = new List<IFilterSpecification<LiquiditySymbolMapping>>();

        if (provider != null)
            filters.Add(
                LiquiditySymbolMappingFilterSpecification.Provider((LiquidityProvider)provider)
            );

        if (query != null)
            filters.Add(LiquiditySymbolMappingFilterSpecification.Symbol(query));

        var (result, total) = await _liquiditySymbolMappingRepository.Filter(take, skip, filters);

        return (_mapper.Map<IEnumerable<LiquiditySymbolMappingDto>>(result), total);
    }

    public async Task<IEnumerable<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappings(
        LiquidityProvider? provider = null
    )
    {
        var result = await _liquiditySymbolMappingRepository.Filter(x => x.Provider == provider);

        return _mapper.Map<IEnumerable<LiquiditySymbolMappingDto>>(result);
    }

    public async Task<IEnumerable<LiquiditySymbolMappingDto>> GetLiquiditySymbolMappingsFromSymbol(
        string symbol
    )
    {
        var result = await _liquiditySymbolMappingRepository.Filter(x => x.Symbol == symbol);

        return _mapper.Map<IEnumerable<LiquiditySymbolMappingDto>>(result);
    }

    public async Task UpdateLiquiditySymbolMapping(Guid id, UpdateLiquiditySymbolMappingForm form)
    {
        var liquiditySymbolMapping = await _liquiditySymbolMappingRepository.FindOne(x =>
            x.Id == id
        );

        if (liquiditySymbolMapping == null)
        {
            throw new ArgumentException("Liquidity symbol mapping not found");
        }

        var updatedLiquiditySymbolMapping = _mapper.Map(form, liquiditySymbolMapping);

        await _liquiditySymbolMappingRepository.Update(updatedLiquiditySymbolMapping);
    }

    public async Task<LiquiditySymbolMappingDto> CreateLiquiditySymbolMapping(
        AddLiquiditySymbolMappingForm form
    )
    {
        var liquiditySymbolMapping = _mapper.Map<LiquiditySymbolMapping>(form);
        var result = await _liquiditySymbolMappingRepository.Add(liquiditySymbolMapping);

        return _mapper.Map<LiquiditySymbolMappingDto>(result);
    }
}
