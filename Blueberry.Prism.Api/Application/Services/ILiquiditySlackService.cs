namespace Blueberry.Prism.Api.Application.Services;

public interface ILiquiditySlackService
{
    public Task SendMessage(List<(string Symbol, decimal Difference)> breaks);
}
