namespace Blueberry.Prism.Api.Infrastructure.Clients.IsamApi.Dtos;

public class BalancesResponseDto
{
    public string AccountNo { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = string.Empty;
}
