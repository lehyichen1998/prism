using MetaQuotes.MT5ManagerAPI;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Services;

public interface IMt5Manager : IDisposable
{
    public CIMTAdminAPI AdminClient { get; set; }
    public CIMTManagerAPI ManagerClient { get; set; }
    public Task AdminConnect(string serverName);
    public Task ManagerConnect(string serverName);
}
