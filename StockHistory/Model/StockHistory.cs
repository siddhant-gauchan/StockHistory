namespace StockHistory.Model
{
    public class StockHistoryModel
    {
        public StockHistoryModel()
        {
            intervals.Clear();
            GapUpSelected = -1;
            VolumeSelected = -1;
        }
        public string symbol { get; set; }
        public List<Historical> historical { get; set; }
        public int GapUpSelected { get; set; }
        public int VolumeSelected { get; set; }
        public Dictionary<int, string> Data =>
                                  new Dictionary<int, string>{
                                        { (int)Strat.Top20Volume, "Top 20 Volume" },
                                        { (int)Strat.Top50Volume, "Top 50 Volume" },
                                        { (int)Strat.To20OpenHighDiff, "Top 20 OpenHigh Diff" },
                                        { (int)Strat.Top50OpenHighDiff, "Top 50 OpenHigh Diff" },
                                        { (int)Strat.Last7TradingDays,"Last 7 trading days"},
                                        { (int)Strat.Last30TradingDays,"Last 30 trading days"},
                                        { (int)Strat.Last60TradingDays, "Last 60 trading days" },
                                        { (int)Strat.Top20OpenLowDiff, "Top 20 OpenLow Diff" },
                                        { (int)Strat.Top50OpenLowDiff, "Top 50 OpenLow Diff" },
                                  };

        public Dictionary<int, string> Volume =>
            new Dictionary<int, string>
            {   {-1, "All"},
                {1000000, "> 1 Million" },
                {2000000, "> 2 Million" },
                {5000000, "> 5 Million" },
                {10000000, "> 10 Million" },
                {15000000, "> 15 Million" },
                {20000000, "> 20 Million" },
                {50000000, "> 50 Million" }
            };
        
        public Dictionary<int, string> GapUp =>
            new Dictionary<int, string>
            {   {-1, "All"},
                {5, "> 5 %" },
                {10, "> 10 %" },
                {20, "> 20%" },
                {30, "> 30%" },
                {40, "> 40%" },
                {50, "> 50%" }               
            };

        public List<decimal> intervals => Enumerable.Range(-50 / 5, (300 - (-50)) / 5 + 1)
                                             .Select(x => x * 5M)
                                             .ToList();

        public List<PriceDistribution> OpenHighReturns { get; set; }
        public List<PriceDistribution> OpenCloseRturns { get; set; }

        public StatsModel OpenHighStats { get; set; }
        public StatsModel OpenCloseStats { get; set; }

    }
}
