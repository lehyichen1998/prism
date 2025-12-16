using Blueberry.Prism.Api.Infrastructure.Clients.Slack;
using SlackNet.Blocks;
using SlackNet.WebApi;

namespace Blueberry.Prism.Api.Application.Services;

public class LiquiditySlackService : ILiquiditySlackService
{
    private readonly ISlackClient _slackClient;

    public LiquiditySlackService(ISlackClient slackClient)
    {
        _slackClient = slackClient;
    }

    public async Task SendMessage(List<(string Symbol, decimal Difference)> breaks)
    {
        if (!breaks.Any())
            return;

        var message = new Message
        {
            Channel = SlackChannel.OpsAlerts.ToString(),
            Text = "Trade Break Alert",
            LinkNames = true,
        };
        message.Blocks.Add(
            new HeaderBlock { Text = new PlainText { Text = ":alert: Trade Break Alert :alert:" } }
        );

        var messageText =
            ":small_blue_diamond: *Issue:* Out-trade\n" + ":small_blue_diamond: *Symbol:*\n";

        foreach (var (symbol, difference) in breaks)
        {
            messageText += $"      :small_blue_diamond: {symbol}, {difference:F2} volume\n";
        }

        message.Blocks.Add(
            new SectionBlock { Text = new Markdown { Text = messageText.TrimEnd() } }
        );

        await _slackClient.Send(message);
    }
}
