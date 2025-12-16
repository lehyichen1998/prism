using MetaQuotes.MT5CommonAPI;
using MetaQuotes.MT5ManagerAPI;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Services;

public class Mt5Manager : IMt5Manager
{
    public CIMTAdminAPI AdminClient { get; set; }
    public CIMTManagerAPI ManagerClient { get; set; }
    private readonly IConfiguration _configuration;

    public Mt5Manager(CIMTAdminAPI admin, CIMTManagerAPI manager, IConfiguration configuration)
    {
        _configuration = configuration;
        AdminClient = admin;
        ManagerClient = manager;
    }

    public async Task AdminConnect(string serverName)
    {
        await Login(serverName, true);
    }

    public async Task ManagerConnect(string serverName)
    {
        await Login(serverName);
    }

    private async Task Login(string serverName, bool isAdmin = false)
    {
        var mt5ManagerSettings = _configuration.GetSection("Mt5ManagerSettings");
        var login = mt5ManagerSettings.GetValue<ulong>($"{serverName}Login");
        var password = mt5ManagerSettings.GetValue<string>($"{serverName}Password");
        var host = mt5ManagerSettings.GetValue<string>($"{serverName}Host");

        if (isAdmin)
        {
            var result = await Task.Run(
                () =>
                    AdminClient?.Connect(
                        host,
                        login,
                        password,
                        null,
                        CIMTAdminAPI.EnPumpModes.PUMP_MODE_NEWS,
                        15000
                    )
            );

            if (result != MTRetCode.MT_RET_OK)
            {
                throw new Exception(
                    $"Failed to connect to admin trading server {serverName} with error {result}"
                );
            }
        }

        if (!isAdmin)
        {
            var result = await Task.Run(
                () =>
                    ManagerClient?.Connect(
                        host,
                        login,
                        password,
                        null,
                        CIMTManagerAPI.EnPumpModes.PUMP_MODE_NONE,
                        15000
                    )
            );

            if (result != MTRetCode.MT_RET_OK)
            {
                throw new Exception(
                    $"Failed to connect to manager trading server {serverName} with error {result}"
                );
            }
        }
    }

    public void Dispose()
    {
        AdminClient?.Disconnect();
        AdminClient?.Release();
        ManagerClient?.Disconnect();
        ManagerClient?.Release();
    }
}
