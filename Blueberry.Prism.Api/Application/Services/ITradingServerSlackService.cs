namespace Blueberry.Prism.Api.Application.Services;

public interface ITradingServerSlackService
{
    public Task SendMessage(
        List<(string ServerName, decimal FreeMemoryPercentage)> freeMemoryPercentages
    );

    public Task SendMessage(
        IEnumerable<string> Symbols, string SlackTeamChannel
    );
}
