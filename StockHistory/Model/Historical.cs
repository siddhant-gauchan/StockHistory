namespace StockHistory.Model
{
    public class Historical
    {
        public string DateTime { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public decimal Volume { get; set; }
        public decimal change { get; set; }
        public double? changePercent { get; set; }
        public decimal vwap { get; set; }

        public decimal OpenHighDiff => Math.Round(High - Open, 2);
        public decimal CloseHighDiff => Math.Round(High - Close, 2);
        public decimal OpenCloseDiff => Math.Round(Open - Close, 2);

        public decimal OpenHighReturns => Open !=0 ? Math.Round((High - Open) / Open * 100, 2):0;
        
        public decimal OpenCloseRturns => Close !=0? Math.Round((Open - Close) / Close * 100, 2):0;

        public decimal OpenLowDiff => Open - Low;
        public string closedAboveLow => Close > Low == true ? "Yes" : "No";

        public bool StrongClose => Open < Close ? true : false;

        public decimal GapUpPercentage { get; set; }
        public decimal GainLossPercentage { get; set; }

    }
}
