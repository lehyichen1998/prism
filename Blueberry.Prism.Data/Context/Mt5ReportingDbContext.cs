using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Context;

public class Mt5ReportingDbContext : DbContext
{
    private readonly string _connectionString;

    public Mt5ReportingDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Mt5ReportingDbContext(
        DbContextOptions<Mt5ReportingDbContext> options,
        string connectionString
    )
        : base(options)
    {
        _connectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseMySQL(_connectionString);
    }
}
