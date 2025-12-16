namespace Blueberry.Prism.Api.Infrastructure.Clients.OneZero26DApi.Services;

public interface IOneZero26DApiClient
{
    public Task<HttpResponseMessage> Get(string uri);
    public Task<HttpResponseMessage> Post<T>(string uri, T body);
}
