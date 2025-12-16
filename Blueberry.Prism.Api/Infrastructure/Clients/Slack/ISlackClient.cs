using SlackNet.Events;
using SlackNet.WebApi;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Slack;

public interface ISlackClient
{
    public Task<MessageEvent?> Send(Message message);

    [Obsolete("Use Send(Message message) instead.")]
    public Task Send(SlackChannel recipient, string message);

    [Obsolete("Use Send(Message message) instead.")]
    public Task Send(SlackChannel recipient, string message, BlockMessage blockMessage);

    public Task<string?> GetUserIdByEmail(string email);
}
