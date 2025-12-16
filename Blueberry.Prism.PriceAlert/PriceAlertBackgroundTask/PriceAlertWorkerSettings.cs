namespace Blueberry.Prism.PriceAlert;

public class PriceAlertWorkerSettings
{
    public bool Enabled { get; set; }
    public int TimeIntervalInSeconds { get; set; }
    public string SlackTeamChannel { get; set; }
}