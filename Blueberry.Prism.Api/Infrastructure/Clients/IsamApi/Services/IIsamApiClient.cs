namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Services;

public interface IIsamApiClient
{
    public Task<HttpResponseMessage> Get(string uri);
    public Task<HttpResponseMessage> Post<T>(string uri, T body);
}
