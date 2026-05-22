namespace StockHistory.Model
{
    public class Movers
    {
        public string symbol { get; set; }
        public string name { get; set; }
        public decimal price { get; set; }
        public decimal changesPercentage  { get; set; }
        public decimal change { get; set; }
        public decimal open { get; set; }
        public decimal dayLow { get; set; }
        public decimal dayHigh { get; set; }
        public decimal yearHigh { get; set; }
        public decimal yearLow { get; set; }
        public long volume { get; set; }
        public string exchange { get; set; }
    }
}
