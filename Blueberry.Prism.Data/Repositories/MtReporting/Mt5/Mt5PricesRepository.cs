using System.Runtime.CompilerServices;
using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Entities.MtReporting;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Repositories;

public class Mt5PricesRepository : IMt5PricesRepository
{
    private readonly ReportingServerResolver _serverResolver;

    public Mt5PricesRepository(ReportingServerResolver serverResolver)
    {
        _serverResolver = serverResolver;
    }

    public async Task<List<MtPrice>> ExecuteSQL(string databaseName, string sql)
    {
        var connectionString = _serverResolver.GetConnectionString(databaseName);

        await using var dbContext = new Mt5ReportingDbContext(connectionString);
        var formattedSql = FormattableStringFactory.Create(sql            
        );

        var prices = await dbContext.Database.SqlQuery<MtPrice>(formattedSql).ToListAsync();

        return prices ?? new List<MtPrice>();
    }
}
