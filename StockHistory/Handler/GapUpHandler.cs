using StockHistory.Client.Interface;
using StockHistory.Handler.Interface;
using StockHistory.Model;
using StockHistory.Repository.Interface;

namespace StockHistory.Handler
{
    public class GapUpHandler : IGapUpHandler
    {
        private IGapUpClient _gapUpClient;
        private ITickerSummaryRepository _tickerSummaryRepository;
        public GapUpHandler(IGapUpClient gapUpClient, ITickerSummaryRepository tickerSummaryRepository)
        {
            _gapUpClient = gapUpClient;
            _tickerSummaryRepository = tickerSummaryRepository;
        }

        public async Task<TickerSummary> Get(string symbol, string date,double percentageChange)
        {
            var response = await _gapUpClient.GetTickerSummary(symbol, date);
            if (response != null)
            {
                response.percentageChange = percentageChange;
               // _tickerSummaryRepository.Insert(response);
            }
            return response;
        }

        public async Task<List<TickerSummary>> GetAll()
        {
            var result = _tickerSummaryRepository.GetAll();
            return result;
        }

    }
}
