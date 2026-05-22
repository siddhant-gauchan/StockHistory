using StockHistory.Client.Interface;
using StockHistory.Manager.Interface;
using StockHistory.Model;
using StockHistory.Repository.Interface;

namespace StockHistory.Manager
{
    public class StockHistoryManager : IStockHistoryManager
    {
        private readonly IStockHistoryRepository _stockHistoryRepository;
        private readonly IStockHistoryClient _stockHistoryClient;

        public StockHistoryManager(IStockHistoryRepository stockHistoryRepository,
            IStockHistoryClient stockHistoryClient)
        {
            _stockHistoryClient = stockHistoryClient;
            _stockHistoryRepository = stockHistoryRepository;
        }

        public async Task<StockHistoryData> GetStockHistory(string symbol)
        {
            var stockHistory = _stockHistoryRepository.GetData(symbol);

            var lastRecordSaved = DateTimeOffset.Parse(stockHistory.historical.OrderByDescending(x => Convert.ToDateTime(x.DateTime)).ToList().FirstOrDefault().DateTime);
            var updateDB = lastRecordSaved < DateTime.Today ? true : false;

            if (stockHistory != null && !updateDB)
            {
                return stockHistory;
            }

            stockHistory = await _stockHistoryClient.GetHistoricalDataPrice(symbol);
            if (stockHistory != null)
            {
                PriceDistribution(stockHistory);
                return stockHistory;
            }
            return new StockHistoryData();
        }

        private void PriceDistribution(StockHistoryData stockHistory)
        {
            stockHistory.returnsModel = new ReturnsModel();
            OpenHighPriceDistribution(stockHistory);
            OpenClosePriceDistribution(stockHistory);
        }

        private void OpenClosePriceDistribution(StockHistoryData stockHistory)
        {
            // open close           
            stockHistory.returnsModel.OpenCloseRturns = new List<PriceDistribution>();
            decimal cumulativeProbabilityoc = 0;          
            
            var totalcount = stockHistory.historical.Count();
            var count1oc = stockHistory.historical.Count(x => x.OpenCloseRturns < -50);
            var count2oc = stockHistory.historical.Count(x => x.OpenCloseRturns > 300);
            decimal probablity1oc = ((decimal)count1oc / totalcount);
            decimal probablity2oc = ((decimal)count2oc / totalcount);
            cumulativeProbabilityoc = probablity1oc + cumulativeProbabilityoc;
            stockHistory.returnsModel.OpenCloseRturns.Add(new PriceDistribution { frequency = count1oc, intervals = new List<decimal> { -51}, interval = "<-50%", probablity = probablity1oc, cumulativeProbability = cumulativeProbabilityoc });

            for (int i = 0; i < stockHistory.openCloseIntervals.Count - 1; i++)
            {
                string intervalLabel = $"{stockHistory.openCloseIntervals[i]}% to {stockHistory.openCloseIntervals[i + 1]}%";
                int count = stockHistory.historical.Count(x => x.OpenCloseRturns > stockHistory.openCloseIntervals[i] && x.OpenCloseRturns <= stockHistory.openCloseIntervals[i + 1]);

                decimal probablity = ((decimal)count / totalcount);
                cumulativeProbabilityoc = probablity + cumulativeProbabilityoc;
                stockHistory.returnsModel.OpenCloseRturns.Add(new PriceDistribution { intervals = new List<decimal> { stockHistory.openCloseIntervals[i], stockHistory.openCloseIntervals[i + 1] }, interval = intervalLabel, frequency = count, probablity = probablity, cumulativeProbability = cumulativeProbabilityoc });
            }
            cumulativeProbabilityoc = probablity2oc + cumulativeProbabilityoc;
            stockHistory.returnsModel.OpenCloseRturns.Add(new PriceDistribution { intervals = new List<decimal> {  301 },  frequency = count2oc, interval = ">300%", probablity = probablity2oc, cumulativeProbability = cumulativeProbabilityoc });
        }

        private void OpenHighPriceDistribution(StockHistoryData stockHistory)
        {
            //open high
            stockHistory.returnsModel.OpenHighReturns = new List<PriceDistribution>();
            
            decimal cumulativeProbability = 0;
            var totalcount = stockHistory.historical.Count();           
            var count1oh = stockHistory.historical.Count(x => x.OpenHighReturns > 500);         
            decimal probability1oh = ((decimal)count1oh / totalcount);         

            for (int i = 0; i < stockHistory.openHighIntervals.Count - 1; i++)
            {
                string intervalLabel = $"{stockHistory.openHighIntervals[i]}% to {stockHistory.openHighIntervals[i + 1]}%";
                int count = stockHistory.historical.Count(x => x.OpenHighReturns >= stockHistory.openHighIntervals[i] && x.OpenHighReturns < stockHistory.openHighIntervals[i + 1]);

                decimal probablity = ((decimal)count / totalcount);
                cumulativeProbability = probablity + cumulativeProbability;
                stockHistory.returnsModel.OpenHighReturns.Add(new PriceDistribution { intervals = new List<decimal>{ stockHistory.openHighIntervals[i], stockHistory.openHighIntervals[i + 1] }, interval = intervalLabel, frequency = count, probablity = probablity, cumulativeProbability = cumulativeProbability });
            }
            cumulativeProbability = probability1oh + cumulativeProbability;
            stockHistory.returnsModel.OpenHighReturns.Add(new PriceDistribution { intervals = new List<decimal> { 501}, frequency = count1oh, interval = ">500%", probablity = probability1oh, cumulativeProbability = cumulativeProbability });
        }
    }
}
