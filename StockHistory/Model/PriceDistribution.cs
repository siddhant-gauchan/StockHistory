namespace StockHistory.Model
{
    public class PriceDistribution
    {
        public string interval { get; set; }
        public List<decimal> intervals { get; set; }
        public int frequency { get; set; }
        public decimal probablity { get; set; }
        public decimal cumulativeProbability { get; set; }
        public decimal? volume { get; set; }
        public string date { get; set; }
    }
}
