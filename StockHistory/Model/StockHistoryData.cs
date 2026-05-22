namespace StockHistory.Model
{
    public class StockHistoryData
    {
        public StockHistoryData()
        {
            openHighIntervals = Enumerable.Range(0, (500 / 5) + 1)
                                     .Select(x => x * 5M)
                                     .ToList();

            openCloseIntervals = Enumerable.Range(-50 / 5, (300 - (-50)) / 5 + 1)
                                           .Select(x => x * 5M)
                                           .ToList();
        }
        public List<Historical> historical { get; set; }

        public List<decimal> openCloseIntervals { get; set; }
        public List<decimal> openHighIntervals { get; set; }

       public ReturnsModel returnsModel { get; set; }
    }
}
