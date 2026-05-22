using StockHistory.Model;

namespace StockHistory.Repository.Interface
{
    public interface IStockHistoryRepository
    {
        StockHistoryModel Get(string symbol);
        StockHistoryData GetData(string symbol);
        int Insert(StockHistoryModel stockHistoryModel);
        int Update(StockHistoryModel stockHistoryModel);
    }
}
