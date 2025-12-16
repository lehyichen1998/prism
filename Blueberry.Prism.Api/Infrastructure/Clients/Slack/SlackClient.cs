using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SlackNet;
using SlackNet.Blocks;
using SlackNet.Events;
using SlackNet.WebApi;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Slack;

public class SlackClient : ISlackClient
{
    private readonly IOptionsMonitor<SlackSettings> _settings;
    private readonly IHttpClientFactory _factory;
    private readonly ISlackApiClient _api;

    public SlackClient(IOptionsMonitor<SlackSettings> settings, IHttpClientFactory factory)
    {
        _settings = settings;
        _factory = factory;
        _api = new SlackApiClient(_settings.CurrentValue.SlackAccessToken);
    }

    public async Task<MessageEvent?> Send(Message message)
    {
        if (!_settings.CurrentValue.SlackNotificationsEnabled)
            return null;

        var result = await _api.Chat.PostMessage(message);
        if (result == null)
            return null;

        return result.Message;
    }

    public async Task Send(SlackChannel recipient, string message)
    {
        await Send(recipient, message, null);
    }

    public async Task Send(SlackChannel recipient, string message, BlockMessage? blocks)
    {
        if (!_settings.CurrentValue.SlackNotificationsEnabled)
            return;

        var payload = new
        {
            text = message,
            channel = recipient.ToString(),
            link_names = true,
            blocks = blocks?.Blocks,
        };

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        var json = JsonSerializer.Serialize(payload, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var client = _factory.CreateClient();

        using var request = new HttpRequestMessage();

        request.RequestUri = new Uri("https://slack.com/api/chat.postMessage", UriKind.Absolute);
        request.Content = content;
        request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
        request.Method = HttpMethod.Post;
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            _settings.CurrentValue.SlackAccessToken
        );

        var response = await client.SendAsync(request);

        return;
    }

    public async Task<string?> GetUserIdByEmail(string email)
    {
        try
        {
            var user = await _api.Users.LookupByEmail(email);

            return user.Id;
        }
        catch (SlackException)
        {
            return null;
        }
    }
}
