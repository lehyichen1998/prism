using System.Text.Json;

namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Services;

public class IsamApiClient : IIsamApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public IsamApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<HttpResponseMessage> Get(string uri)
    {
        _httpClient.DefaultRequestHeaders.Remove("X-Token");
        var token = await GetToken();
        _httpClient.DefaultRequestHeaders.Add("X-Token", token);
        return await _httpClient.GetAsync(uri);
    }

    public async Task<HttpResponseMessage> Post<T>(string uri, T body)
    {
        var token = await GetToken();
        _httpClient.DefaultRequestHeaders.Add("X-Token", token);
        return await _httpClient.PostAsJsonAsync(uri, body);
    }

    private async Task<string> GetToken()
    {
        var username = _configuration["Secrets:IsamUsername"];
        var password = _configuration["Secrets:IsamPassword"];

        var response = await _httpClient.PostAsJsonAsync("login", new { username, password });
        var content = await response.Content.ReadAsStringAsync();
        var token = JsonDocument.Parse(content).RootElement.GetProperty("token").GetString();
        return token ?? "";
    }
}
