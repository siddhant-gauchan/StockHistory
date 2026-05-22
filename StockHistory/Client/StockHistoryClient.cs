using Microsoft.Extensions.Options;
using StockHistory.Client.Interface;
using StockHistory.Enum;
using StockHistory.Helper.Interface;
using StockHistory.Model;
using System.Text.Json;
using YahooFinanceApi;

namespace StockHistory.Client
{
    public class StockHistoryClient : IStockHistoryClient
    {
        private readonly IHttpHelper _httpHelper;
        public StockHistoryClient(IHttpHelper httpHelper)
        {
            _httpHelper = httpHelper;
        }
        public async Task<StockHistoryModel> GetHistoricalPrice(string symbol)
        {
            
           var history = await Yahoo.GetHistoricalAsync(symbol, new DateTime(2016, 1, 1), new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day), Period.Daily);

            var serialize = JsonSerializer.Serialize(history);
            var test = JsonSerializer.Deserialize<List<Historical>>(serialize);
            return new StockHistoryModel { historical = test };

            return await _httpHelper.GetResponse<StockHistoryModel>($"/historical-price-full/{symbol}",Provider.FPM);
        }

        public async Task<StockHistoryData> GetHistoricalDataPrice(string symbol)
        {
            return await _httpHelper.GetResponse<StockHistoryData>($"/historical-price-full/{symbol}", Provider.FPM);
        }
    }
}
