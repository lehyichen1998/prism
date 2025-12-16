using AutoMapper;
using Blueberry.Prism.Api.Application.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Dtos;
using Blueberry.Prism.Api.Infrastructure.Clients.ScopeMarkets.Dtos;

namespace Blueberry.Prism.Api.Application.Mappings;

public class ReportProfile : Profile
{
    public ReportProfile()
    {
        CreateMap<ActivitiesSummaryReportDto, EodReportDto>()
            .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.ClosingBalance))
            .ForMember(
                dest => dest.EquityDayChange,
                opt =>
                    opt.MapFrom(src =>
                        src.Equity - src.OpeningBalance - src.Deposit - src.Withdrawal
                    )
            )
            .ForMember(
                dest => dest.BalanceDayChange,
                opt =>
                    opt.MapFrom(src =>
                        src.ClosingBalance - src.OpeningBalance - src.Deposit - src.Withdrawal
                    )
            )
            .ForMember(dest => dest.Commission, opt => opt.MapFrom(src => src.Fees))
            .IgnoreAllPropertiesWithAnInaccessibleSetter();

        CreateMap<AccountSummaryReportDto, EodReportDto>()
            .ForMember(dest => dest.Equity, opt => opt.MapFrom(src => src.AccountEquity))
            .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => src.CashBalanceCF))
            .ForMember(
                dest => dest.EquityDayChange,
                opt =>
                    opt.MapFrom(src =>
                        src.AccountEquity
                        - src.Deposits
                        - src.Withdrawals
                        - src.CashBalanceBF
                        - src.UnrealisedPL
                    )
            )
            .ForMember(
                dest => dest.BalanceDayChange,
                opt => opt.MapFrom(src => src.CashBalanceCF - src.CashBalanceBF)
            )
            .ForMember(dest => dest.TradePL, opt => opt.MapFrom(src => src.RealisedPL))
            .ForMember(dest => dest.Dividends, opt => opt.MapFrom(src => src.Fees))
            .ForMember(dest => dest.Financing, opt => opt.MapFrom(src => src.SwapsFinancing))
            .ForMember(dest => dest.Commission, opt => opt.MapFrom(src => src.Commissions))
            .ForMember(dest => dest.AdhocFees1, opt => opt.MapFrom(src => src.CcyConversion))
            .ForMember(dest => dest.AdhocFees2, opt => opt.MapFrom(src => src.ImpactOfFx))
            .ForMember(dest => dest.MarginUsed, opt => opt.MapFrom(src => src.RequiredMargin * -1))
            .IgnoreAllPropertiesWithAnInaccessibleSetter();

        CreateMap<ScopeMarketsEodReportDto, EodReportDto>();
    }
}
