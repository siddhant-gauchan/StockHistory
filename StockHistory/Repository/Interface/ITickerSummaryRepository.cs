using StockHistory.Model;

namespace StockHistory.Repository.Interface
{
    public interface ITickerSummaryRepository
    {
        int Insert(TickerSummary tickerSummary);
        List<TickerSummary> GetAll();
    }
}
