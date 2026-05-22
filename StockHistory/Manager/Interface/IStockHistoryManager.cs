using StockHistory.Model;

namespace StockHistory.Manager.Interface
{
    public interface IStockHistoryManager
    {
        Task<StockHistoryData> GetStockHistory(string symbol);
    }
}
