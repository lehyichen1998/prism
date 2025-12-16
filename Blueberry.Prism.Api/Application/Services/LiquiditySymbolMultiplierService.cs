using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.FilterSpecifications;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquiditySymbolMultiplierService : ILiquiditySymbolMultiplierService
{
    private readonly IMapper _mapper;
    private readonly ILiquiditySymbolMultiplierRepository _liquiditySymbolMultiplierRepository;

    public LiquiditySymbolMultiplierService(
        IMapper mapper,
        ILiquiditySymbolMultiplierRepository liquiditySymbolMultiplierRepository
    )
    {
        _mapper = mapper;
        _liquiditySymbolMultiplierRepository = liquiditySymbolMultiplierRepository;
    }

    public async Task<(
        IEnumerable<LiquiditySymbolMultiplierDto>,
        int total
    )> GetLiquiditySymbolMultipliers(int take, int skip, string? query = null)
    {
        var filters = new List<IFilterSpecification<LiquiditySymbolMultiplier>>();

        if (query != null)
            filters.Add(LiquiditySymbolMultiplierFilterSpecification.Symbol(query));

        var (result, total) = await _liquiditySymbolMultiplierRepository.Filter(
            take,
            skip,
            filters
        );

        return (_mapper.Map<IEnumerable<LiquiditySymbolMultiplierDto>>(result), total);
    }

    public async Task<IEnumerable<LiquiditySymbolMultiplierDto>> GetLiquiditySymbolMultipliers()
    {
        var result = await _liquiditySymbolMultiplierRepository.Filter(x => true);

        return _mapper.Map<IEnumerable<LiquiditySymbolMultiplierDto>>(result);
    }
}
