using Blueberry.Prism.Api.Infrastructure.Clients.Slack;
using SlackNet.Blocks;
using SlackNet.WebApi;

namespace Blueberry.Prism.Api.Application.Services;

public class TradingServerSlackService : ITradingServerSlackService
{
    private readonly ISlackClient _slackClient;

    public TradingServerSlackService(ISlackClient slackClient)
    {
        _slackClient = slackClient;
    }

    public async Task SendMessage(
        List<(string ServerName, decimal FreeMemoryPercentage)> freeMemoryPercentages
    )
    {
        if (!freeMemoryPercentages.Any())
            return;

        var message = new Message
        {
            Channel = SlackChannel.OpsAlerts.ToString(),
            Text = "Memory usage at high levels!",
            LinkNames = true,
        };
        message.Blocks.Add(
            new HeaderBlock
            {
                Text = new PlainText { Text = ":alert: Memory usage at high levels! :alert:" },
            }
        );

        if (freeMemoryPercentages.Count() == 1)
        {
            message.Blocks.Add(
                new SectionBlock
                {
                    Text = new Markdown
                    {
                        Text =
                            $"<!subteam^{SlackUserGroupIDs.OperationsTeam}> Check memory on {freeMemoryPercentages.First().ServerName}! Free memory is at {freeMemoryPercentages.First().FreeMemoryPercentage:F2}%.",
                    },
                }
            );

            await _slackClient.Send(message);
            return;
        }

        var messageText = $"<!subteam^{SlackUserGroupIDs.OperationsTeam}>\n";

        foreach (var (serverName, freeMemoryPercentage) in freeMemoryPercentages)
        {
            messageText +=
                $"• Check memory on {serverName}! Free memory is at {freeMemoryPercentage:F2}%.\n";
        }

        message.Blocks.Add(
            new SectionBlock { Text = new Markdown { Text = messageText.TrimEnd() } }
        );

        await _slackClient.Send(message);
    }

    public async Task SendMessage(
        IEnumerable<string> Symbols,
        string SlackTeamChannel
    )
    {
        var message = new Message
        {
            Channel = SlackTeamChannel,
            Text = "Prices are not updated!",
            LinkNames = true,
        };

        message.Blocks.Add(
            new HeaderBlock
            {
                Text = new PlainText { Text = ":alert: Prices not updated! :alert:" },
            }
        );

        message.Blocks.Add(
            new SectionBlock
            {
                Text = new Markdown
                {
                    Text =
                        $"⚠️ {Symbols.Count()} Prices Require Attention " +
                        $"\n Some of the affected prices include: {string.Join(",", Symbols.Take(5))}.",
                }
            }
        );
       
        await _slackClient.Send(message);
        return;
    }
}
