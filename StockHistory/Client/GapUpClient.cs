using StockHistory.Client.Interface;
using StockHistory.Enum;
using StockHistory.Helper.Interface;
using StockHistory.Model;

namespace StockHistory.Client
{
    public class GapUpClient : IGapUpClient
    {
        private readonly IHttpHelper _httpHelper;

        public GapUpClient(IHttpHelper httpHelper)
        {
            _httpHelper = httpHelper;
        }
        public async Task<TickerSummary> GetTickerSummary(string symbol, string date)
        {
      
            var url = $"/open-close/{symbol}/{date}?adjusted=true";
            var response = await _httpHelper.GetResponse<TickerSummary>(url,Provider.Polygon);
            return response;
        }
    }
}
