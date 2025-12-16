using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Data.Enums;
using Blueberry.Prism.Data.Repositories;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingServerService : ITradingServerService
{
    private readonly IMapper _mapper;
    private readonly ITradingServerRepository _tradingServerRepository;

    public TradingServerService(IMapper mapper, ITradingServerRepository tradingServerRepository)
    {
        _mapper = mapper;
        _tradingServerRepository = tradingServerRepository;
    }

    public async Task<IEnumerable<TradingServerDto>> GetTradingServers(
        TradingPlatform? platform = null,
        bool? isActive = null
    )
    {
        var servers = await _tradingServerRepository.Filter(x =>
            (isActive == null || x.IsActive == isActive)
            && (platform == null || x.Platform == platform)
        );

        return _mapper.Map<List<TradingServerDto>>(servers);
    }

    public async Task UpdateTradingServer(Guid id, string action)
    {
        var server = await _tradingServerRepository.FindOne(x => x.Id == id);

        if (server == null)
        {
            throw new ArgumentException("Server not found");
        }

        server.IsActive = action == "enable";
        await _tradingServerRepository.Update(server);
    }

    public async Task UpdateTradingServer(Guid id, UpdateTradingServerForm form)
    {
        var tradingServer = await _tradingServerRepository.FindOne(x => x.Id == id);

        if (tradingServer == null)
        {
            throw new ArgumentException("Trading server not found");
        }

        var updatedTradingServer = _mapper.Map(form, tradingServer);

        await _tradingServerRepository.Update(updatedTradingServer);
    }
}
