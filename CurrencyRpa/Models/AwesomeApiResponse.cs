using System.Text.Json.Serialization;

namespace CurrencyRpa.Models;

public class AwesomeApiResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("codein")]
    public string CodeIn { get; set; } = string.Empty;

    [JsonPropertyName("bid")]
    public string Bid { get; set; } = string.Empty;

    [JsonPropertyName("ask")]
    public string Ask { get; set; } = string.Empty;
}