namespace Blueberry.Prism.Api.Infrastructure.Clients.Slack;

public class SlackSettings
{
    public string SlackAccessToken { get; set; } = string.Empty;
    public bool SlackNotificationsEnabled { get; set; } = false;
}
