using StockHistory.Model;

namespace StockHistory.Client.Interface
{
    public interface IStockHistoryClient
    {
        Task<StockHistoryModel> GetHistoricalPrice(string symbol);
        Task<StockHistoryData> GetHistoricalDataPrice(string symbol);
    }
}
