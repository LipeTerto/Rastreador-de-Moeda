namespace CurrencyRpa.Models;

public class CurrencyQuote
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string CodeIn { get; set; } = string.Empty;
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }
    public DateTime CapturedAt { get; set; }
}