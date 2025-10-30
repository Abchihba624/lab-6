namespace lab6.Models;

public class ExternalServiceSettings
{
    public WeatherApiSettings WeatherApi { get; set; } = new();
    public PaymentGatewaySettings PaymentGateway { get; set; } = new();
}

public class WeatherApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public int Timeout { get; set; }
}

public class PaymentGatewaySettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}