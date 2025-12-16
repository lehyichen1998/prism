using System.ServiceModel;

namespace Blueberry.Prism.Api.Infrastructure.Clients.FinaltoApi.Services;

public class FinaltoApiClient : IFinaltoApiClient
{
    private readonly ChannelFactory<IClientDataServiceChannel> _channelFactory;
    private readonly IClientDataServiceChannel _channel;
    private readonly int _accountId;

    public FinaltoApiClient(FinaltoCredentials credentials)
    {
        var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport)
        {
            Security = { Transport = { ClientCredentialType = HttpClientCredentialType.Basic } },
            MaxReceivedMessageSize = int.MaxValue,
        };

        _channelFactory = new ChannelFactory<IClientDataServiceChannel>(
            binding,
            new EndpointAddress(credentials.Url)
        );

        _channelFactory.Credentials.UserName.UserName = credentials.Username;
        _channelFactory.Credentials.UserName.Password = credentials.Password;
        _accountId = credentials.AccountId;

        _channel = _channelFactory.CreateChannel();
    }

    public async Task<ClientPositionInfo> GetClientOpenPosition()
    {
        return await _channel.GetClientOpenPositionAsync();
    }

    public async Task<AccountInfo> GetAccountInfo()
    {
        return await _channel.GetAccountInfoAsync(_accountId);
    }

    public async Task<AccountPositionInfo[]> GetAccountPositionInfo()
    {
        return await _channel.GetOpenPositionsAsync(new[] { _accountId });
    }

    public async Task<Report> GetReport(DownloadReportRequest request)
    {
        request.AccountId = _accountId;
        return await _channel.DownloadReportAsync(request);
    }

    public void Dispose()
    {
        if (_channelFactory != null)
        {
            if (_channel is ICommunicationObject channel)
            {
                try
                {
                    channel.Close();
                }
                catch
                {
                    channel.Abort();
                }
            }
            _channelFactory.Close();
        }
    }
}
