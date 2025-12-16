namespace Blueberry.Prism.Shared.Facade;

public interface ITradingPriceFacade
{
    Task CheckPricesStatus(string slackTeamChannel);
}
