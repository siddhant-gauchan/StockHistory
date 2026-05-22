namespace StockHistory.Model
{
    public class MoversStats
    {
        public string symbol { get; set; }
        public string name { get; set; }
        public string exchange { get; set; }

        public decimal pmPrice { get; set; }
        public decimal pmChangePercentage { get; set; }
        public decimal pmChange { get; set; }
        public decimal pmDayLow { get; set; }
        public decimal pmDayHigh { get; set; }
        public long pmVolume { get; set; }

        public decimal price { get; set; }
        public decimal changePercentage { get; set; }
        public decimal change { get; set; }
        public decimal open { get; set; }
        public decimal dayLow { get; set; }
        public decimal dayHigh { get; set; }
        public decimal yearHigh { get; set; }
        public decimal yearLow { get; set; }
        public long volume { get; set; }
        
        public decimal openHighInterval { get; set; }       
        public decimal openHightProbability { get; set; }
        public decimal openHighCumulitiveProbablity { get; set; }

        public decimal openCloseInterval { get; set; }       
        public decimal openCloseProbablility { get; set; }
        public decimal openCloseCumulitiveProbablity { get; set; }




    }
}
