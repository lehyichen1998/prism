using Blueberry.Prism.Api.Application.Facades;
using Blueberry.Prism.Api.Application.Filters;
using Blueberry.Prism.Api.Application.Services;
using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Factories;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Lmax.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Mt5Api.Factories;
using Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.MtReporting.Services;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Adapters;
using Blueberry.Prism.Api.Infrastructure.Resolvers;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Extensions;

public static class PrismServiceCollectionExtension
{
    public static IServiceCollection AddPrismServices(this IServiceCollection services)
    {
        services.AddSingleton<IMt5ManagerFactory, Mt5ManagerFactory>();
        services.AddSingleton<IFinaltoApiClientFactory, FinaltoApiClientFactory>();

        services.AddScoped<AuditLogFilter>();

        services.AddScoped<ILiquidityFacade, LiquidityFacade>();
        services.AddScoped<ITradingServerFacade, TradingServerFacade>();
        services.AddScoped<IReportingFacade, ReportingFacade>();

        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<ITradingServerService, TradingServerService>();
        services.AddScoped<ITradingServerExternalService, TradingServerExternalService>();
        services.AddScoped<ITradingServerSlackService, TradingServerSlackService>();
        services.AddScoped<ITradingSymbolService, TradingSymbolService>();
        services.AddScoped<ILiquidityService, LiquidityService>();
        services.AddScoped<ILiquiditySymbolMappingService, LiquiditySymbolMappingService>();
        services.AddScoped<ILiquiditySymbolMultiplierService, LiquiditySymbolMultiplierService>();
        services.AddScoped<ILiquiditySlackService, LiquiditySlackService>();
        services.AddScoped<IEodReportingService, EodReportingService>();
        services.AddScoped<IChargesReportingService, ChargesReportingService>();
        services.AddScoped<IMtReportingChargesService, MtReportingChargesService>();
        services.AddScoped<IReportHistoryService, ReportHistoryService>();
        services.AddScoped<ITradingPriceService, TradingPriceService>();

        services.AddScoped<ITradingSymbolAdapterResolver, TradingSymbolAdapterResolver>();
        services.AddScoped<ITradingServerAdapterResolver, TradingServerAdapterResolver>();
        services.AddScoped<ILiquidityAdapterResolver, LiquidityAdapterResolver>();
        services.AddScoped<IReportingAdapterResolver, ReportingAdapterResolver>();
        services.AddScoped<ITradingPriceAdapterResolver, TradingPriceAdapterResolver>();

        services.AddScoped<ITradingSymbolAdapter, Mt4TradingSymbolAdapter>();
        services.AddScoped<ITradingSymbolAdapter, Mt5TradingSymbolAdapter>();
        services.AddScoped<ITradingServerAdapter, Mt4TradingServerAdapter>();
        services.AddScoped<ITradingServerAdapter, Mt5TradingServerAdapter>();
        services.AddScoped<ILiquidityABookAdapter>(sp =>
        {
            var factory = sp.GetRequiredService<IFinaltoApiClientFactory>();
            var mappingService = sp.GetRequiredService<ILiquiditySymbolMappingService>();
            return new FinaltoLiquidityAdapter(factory, mappingService, LiquidityProvider.Finalto);
        });

        services.AddScoped<ILiquidityABookAdapter>(sp =>
        {
            var factory = sp.GetRequiredService<IFinaltoApiClientFactory>();
            var mappingService = sp.GetRequiredService<ILiquiditySymbolMappingService>();
            return new FinaltoLiquidityAdapter(
                factory,
                mappingService,
                LiquidityProvider.FinaltoAu
            );
        });
        services.AddScoped<ILiquidityABookAdapter, IsamLiquidityAdapter>();
        services.AddScoped<ILiquidityABookAdapter, OneZero26DLiquidityAdapter>();
        services.AddScoped<ILiquidityABookAdapter, MtReportingLiquidityAdapter>();
        services.AddScoped<ILiquidityAdapter>(sp =>
        {
            var factory = sp.GetRequiredService<IFinaltoApiClientFactory>();
            var mappingService = sp.GetRequiredService<ILiquiditySymbolMappingService>();
            return new FinaltoLiquidityAdapter(factory, mappingService, LiquidityProvider.Finalto);
        });
        services.AddScoped<ILiquidityAdapter>(sp =>
        {
            var factory = sp.GetRequiredService<IFinaltoApiClientFactory>();
            var mappingService = sp.GetRequiredService<ILiquiditySymbolMappingService>();
            return new FinaltoLiquidityAdapter(
                factory,
                mappingService,
                LiquidityProvider.FinaltoAu
            );
        });
        services.AddScoped<ILiquidityAdapter, IsamLiquidityAdapter>();
        services.AddScoped<ILiquidityAdapter, OneZero26DLiquidityAdapter>();
        services.AddScoped<IReportingAdapter, FinaltoReportingAdapter>();
        services.AddScoped<IReportingAdapter, LmaxReportingAdapter>();
        services.AddScoped<IReportingAdapter, IsamReportingAdapter>();
        services.AddScoped<IReportingAdapter, OneZero26DReportingAdapter>();
        services.AddScoped<IReportingAdapter, ScopeMarketsReportingAdapter>();
        services.AddScoped<ITradingPriceAdapter, Mt5TradingPriceAdapter>();

        services.AddScoped<IInterestRateConfigurationService, InterestRateConfigurationService>();

        services.AddAutoMapper(cfg =>
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic);

            cfg.AddMaps(assemblies);
        });

        return services;
    }
}
