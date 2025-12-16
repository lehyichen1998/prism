using Blueberry.Prism.Api.Infrastructure.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.Lmax.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Adapters;
using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Adapters;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Infrastructure.Resolvers;

public class ReportingAdapterResolver : IReportingAdapterResolver
{
    private readonly IServiceProvider _serviceProvider;

    public ReportingAdapterResolver(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IReportingAdapter Resolve(LiquidityProvider liquidityProvider)
    {
        var adapterType = liquidityProvider switch
        {
            LiquidityProvider.FinaltoAu => typeof(FinaltoReportingAdapter),
            LiquidityProvider.Lmax => typeof(LmaxReportingAdapter),
            LiquidityProvider.Isam => typeof(IsamReportingAdapter),
            LiquidityProvider.OneZero26D => typeof(OneZero26DReportingAdapter),
            LiquidityProvider.ScopeMarkets => typeof(ScopeMarketsReportingAdapter),
            _ => throw new NotImplementedException(),
        };

        var reportingAdapter =
            _serviceProvider
                .GetServices(typeof(IReportingAdapter))
                .FirstOrDefault(service => service?.GetType() == adapterType) as IReportingAdapter;

        if (reportingAdapter is null)
            throw new Exception($"No reporting adapter found for {liquidityProvider}");

        return reportingAdapter;
    }
}
