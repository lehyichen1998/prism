using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Context;

public class Mt4ReportingDbContext : DbContext
{
    private readonly string _connectionString;

    public Mt4ReportingDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Mt4ReportingDbContext(
        DbContextOptions<Mt4ReportingDbContext> options,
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
