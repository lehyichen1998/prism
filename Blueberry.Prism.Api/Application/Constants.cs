using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Api.Application;

public static class Constants
{
    public static readonly List<LiquidityProvider> ACTIVE_LIQUIDITY_PROVIDERS =
        new List<LiquidityProvider>
        {
            LiquidityProvider.FinaltoAu,
            LiquidityProvider.Isam,
            LiquidityProvider.OneZero26D,
            LiquidityProvider.Blueberry,
        };

    public static readonly List<LiquidityProvider> ACTIVE_REPORTING_LIQUIDITY_PROVIDERS =
        new List<LiquidityProvider>
        {
            LiquidityProvider.FinaltoAu,
            LiquidityProvider.Lmax,
            LiquidityProvider.Isam,
            LiquidityProvider.OneZero26D,
            LiquidityProvider.ScopeMarkets,
        };

    public static readonly List<LiquidityProvider> EXTERNAL_LIQUIDITY_PROVIDERS =
        new List<LiquidityProvider>
        {
            LiquidityProvider.FinaltoAu,
            LiquidityProvider.Isam,
            LiquidityProvider.OneZero26D,
        };
}
