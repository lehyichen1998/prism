using System.Text.Json;

namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Services;

public class OneZero26DApiClient : IOneZero26DApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public OneZero26DApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<HttpResponseMessage> Get(string uri)
    {
        _httpClient.DefaultRequestHeaders.Remove("Authorization");
        var token = await GetToken();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        return await _httpClient.GetAsync(uri);
    }

    public async Task<HttpResponseMessage> Post<T>(string uri, T body)
    {
        var token = await GetToken();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
        return await _httpClient.PostAsJsonAsync(uri, body);
    }

    private async Task<string> GetToken()
    {
        var body = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                { "username", _configuration["Secrets:OneZero26DUsername"] ?? string.Empty },
                { "password", _configuration["Secrets:OneZero26DPassword"] ?? string.Empty },
                { "grant_type", "password" },
                { "rest_version", _configuration["Secrets:OneZero26DVersion"] ?? "1.16" },
            }
        );

        var response = await _httpClient.PostAsync("token", body);

        var content = await response.Content.ReadAsStringAsync();
        var token = JsonDocument.Parse(content).RootElement.GetProperty("access_token").GetString();
        return token ?? "";
    }
}
