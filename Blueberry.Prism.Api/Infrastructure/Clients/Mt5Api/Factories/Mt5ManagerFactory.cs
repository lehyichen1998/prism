using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Services;
using MetaQuotes.MT5CommonAPI;
using MetaQuotes.MT5ManagerAPI;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Factories;

public class Mt5ManagerFactory : IMt5ManagerFactory
{
    private IConfiguration _configuration;

    public Mt5ManagerFactory(IConfiguration configuration)
    {
        _configuration = configuration;
        var managerApiDllPath = Path.Combine(AppContext.BaseDirectory, "External");
        var initResult = SMTManagerAPIFactory.Initialize(managerApiDllPath);

        if (initResult is not MTRetCode.MT_RET_OK)
            throw new Exception("Couldn't initialise manager API.");
    }

    public IMt5Manager Initialise()
    {
        var adminClient = SMTManagerAPIFactory.CreateAdmin(
            SMTManagerAPIFactory.ManagerAPIVersion,
            out var adminResponse
        );

        if (adminResponse is not MTRetCode.MT_RET_OK || adminClient is null)
        {
            var message = $"Couldn't create admin instance ({adminResponse})";
            throw new Exception(message);
        }

        var managerClient = SMTManagerAPIFactory.CreateManager(
            SMTManagerAPIFactory.ManagerAPIVersion,
            out var managerResponse
        );

        if (managerResponse is not MTRetCode.MT_RET_OK || managerClient is null)
        {
            var message = $"Couldn't create manager instance ({managerResponse})";
            throw new Exception(message);
        }

        return new Mt5Manager(adminClient, managerClient, _configuration);
    }
}
