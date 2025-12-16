namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;

public record UpdateSwapRequest(string Symbol, double Bid, double Ask, int swapType);
