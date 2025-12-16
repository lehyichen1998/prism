using Microsoft.Extensions.Configuration;

namespace Blueberry.Prism.Data.Infrastructure.Resolvers;

public class ReportingServerResolver
{
    private readonly IConfiguration _configuration;

    public ReportingServerResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GetConnectionString(string databaseName)
    {
        var host = _configuration["Secrets:MtReportingHost"];
        var username = _configuration["Secrets:MtReportingUser"];
        var password = _configuration["Secrets:MtReportingPassword"];
        var dbName = databaseName;

        var connectionString = $"server={host};uid={username};pwd={password};database={dbName}";
        return connectionString;
    }
}
