using Blueberry.Prism.Data.Entities;
using Blueberry.Prism.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Blueberry.Prism.Data.Context;

public class PrismDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public PrismDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var host = _configuration["DbCredentials:Host"];
        var port = _configuration["DbCredentials:Port"];
        var dbName = _configuration["DbCredentials:Db"];
        var username = _configuration["DbCredentials:User"];
        var password = _configuration["DbCredentials:Password"];

        var connectionString =
            $"Host={host};Port={port};Database={dbName};Username={username};Password={password};";

        options.UseNpgsql(connectionString);
        options.UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TradingServer>().Property(c => c.Platform).HasConversion<string>();
        modelBuilder
            .Entity<TradingServer>()
            .Property(c => c.Id)
            .HasDefaultValueSql("gen_random_uuid()");
        modelBuilder.Entity<AuditLog>().Property(c => c.ActionType).HasConversion<string>();
        modelBuilder.Entity<AuditLog>().Property(c => c.Id).HasDefaultValueSql("gen_random_uuid()");
        modelBuilder
            .Entity<LiquiditySymbolMapping>()
            .Property(c => c.Provider)
            .HasConversion<string>();
        modelBuilder
            .Entity<LiquiditySymbolMapping>()
            .Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");
        modelBuilder
            .Entity<LiquiditySymbolMapping>()
            .HasIndex(p => new { p.Provider, p.Symbol })
            .IsUnique();
        modelBuilder
            .Entity<LiquiditySymbolMultiplier>()
            .Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");
        modelBuilder
            .Entity<TradingServer>()
            .Property(x => x.FreeMemoryThreshold)
            .HasDefaultValue(20);
        modelBuilder.Entity<TradingServer>().Property(x => x.AlertsEnabled).HasDefaultValue(true);
        modelBuilder
            .Entity<ReportHistory>()
            .Property(x => x.History)
            .HasConversion(
                value => JsonConvert.SerializeObject(value),
                serializedValue =>
                    JsonConvert.DeserializeObject<Dictionary<string, decimal>>(serializedValue)
                    ?? new Dictionary<string, decimal>()
            );
        modelBuilder
            .Entity<ReportHistory>()
            .Property(c => c.ReportType)
            .HasConversion<string>()
            .HasDefaultValue(ReportHistoryType.SwapHistory);
        modelBuilder
            .Entity<LiquiditySymbolMapping>()
            .Property(x => x.AlertsEnabled)
            .HasDefaultValue(true);
        modelBuilder
            .Entity<InterestRateConfiguration>()
            .Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");
    }

    public DbSet<TradingServer> TradingServers { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<LiquiditySymbolMapping> LiquiditySymbolMappings { get; set; }
    public DbSet<LiquiditySymbolMultiplier> LiquiditySymbolMultipliers { get; set; }
    public DbSet<ReportHistory> ReportHistories { get; set; }
    public DbSet<InterestRateConfiguration> InterestRateConfigurations { get; set; }
}
