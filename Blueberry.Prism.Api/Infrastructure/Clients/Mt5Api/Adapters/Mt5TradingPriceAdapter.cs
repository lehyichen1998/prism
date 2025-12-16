using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;

public class Mt5TradingPriceAdapter : ITradingPriceAdapter
{
    private readonly IMt5PricesRepository _mt5PricesRepository;
    private readonly IMapper _mapper;

    public Mt5TradingPriceAdapter(IMt5PricesRepository mt5PricesRepository, IMapper mapper)
    {
        _mt5PricesRepository = mt5PricesRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TradingPriceDto>> GetStalePrices(string serverName)
    {
        var sql = $@"
            SELECT ms.time, ms.symbol
            FROM mt5_prices ms
            INNER JOIN mt5_symbols msy
              ON ms.symbol = msy.symbol
            WHERE 
              (msy.path LIKE '%Forex%' OR msy.path LIKE '%Metals%' OR msy.path LIKE '%Indices%' OR msy.path LIKE '%Commodities%' OR msy.path LIKE '%Crypto%' OR msy.path LIKE '%Stocks%')
              AND ms.time <= NOW() - INTERVAL 10 SECOND
        ";
        var prices = await _mt5PricesRepository.ExecuteSQL(serverName, sql);
        return _mapper.Map<IEnumerable<TradingPriceDto>>(prices);
    }
}
