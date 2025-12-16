using Blueberry.Prism.Data.Context;
using Blueberry.Prism.Data.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Repositories;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt4;
using Blueberry.Prism.Data.Repositories.MtReporting.Mt5;
using Microsoft.Extensions.DependencyInjection;

namespace Blueberry.Prism.Data.Extensions;

public static class PrismDbServiceCollection
{
    public static IServiceCollection AddPrismDbServices(this IServiceCollection services)
    {
        services.AddDbContext<PrismDbContext>();
        services.AddTransient<ITradingServerRepository, TradingServerRepository>();
        services.AddTransient<IAuditLogRepository, AuditLogRepository>();
        services.AddTransient<
            ILiquiditySymbolMappingRepository,
            LiquiditySymbolMappingRepository
        >();
        services.AddTransient<
            ILiquiditySymbolMultiplierRepository,
            LiquiditySymbolMultiplierRepository
        >();
        services.AddTransient<IReportHistoryRepository, ReportHistoryRepository>();

        services.AddScoped<IMt4PositionsRepository, Mt4PositionsRepository>();
        services.AddScoped<IMt4PnlRepository, Mt4PnlRepository>();
        services.AddScoped<IMt5PositionsRepository, Mt5PositionsRepository>();
        services.AddScoped<IMt5PnlRepository, Mt5PnlRepository>();
        services.AddScoped<IInterestRateConfigurationRepository, InterestRateConfigurationRepository>();
        services.AddScoped<ReportingServerResolver>();

        services.AddScoped<IMt5PricesRepository, Mt5PricesRepository>();
        return services;
    }
}
