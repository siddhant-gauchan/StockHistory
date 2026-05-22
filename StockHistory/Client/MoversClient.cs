using StockHistory.Client.Interface;
using StockHistory.Enum;
using StockHistory.Helper.Interface;
using StockHistory.Model;

namespace StockHistory.Client
{
    public class MoversClient : IMoversClient
    {
        private IHttpHelper _httpHelper;
        public MoversClient(IHttpHelper httpHelper)
        {
            _httpHelper = httpHelper;
        }
        public  async Task<List< Movers>> GetMovers()
        {
            var result = await _httpHelper.GetResponse<List<Movers>>("/stock_market/gainers",Provider.FPM);
            return result;
        }

        public async Task<List<Movers>> GetQuote(string symbols)
        {
            var result = await _httpHelper.GetResponse<List<Movers>>($"/quote/{symbols}",Provider.FPM);
            return result;
        }
    }
}
