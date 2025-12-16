namespace Blueberry.Prism.Api.Infrastructure.Clients.Slack;

public class SlackChannel
{
    private string _channelName;
    public static readonly SlackChannel OpsAlerts = new("ops-alerts");

    private SlackChannel(string channelName)
    {
        _channelName = channelName;
    }

    public override string ToString()
    {
        return _channelName;
    }
}

public class SlackUserGroupIDs
{
    public static string OperationsTeam = "S06G3T15EBX";
}
