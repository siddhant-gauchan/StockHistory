using System.Text.Json.Serialization;

namespace StockHistory.Model
{
    public class TickerSummary
    {
        [JsonPropertyName("afterHours")]
        public decimal AhPrice { get; set; }

        [JsonPropertyName("preMarket")]
        public decimal PmPrice { get; set; }

        public decimal Close { get; set; }

        [JsonPropertyName("from")]
        public DateTime Date { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Open { get; set; }
        public string Symbol { get; set; }
        public double Volume { get; set; }

        public double percentageChange { get; set; }
    }
}
