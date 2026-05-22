using StockHistory.Model;

namespace StockHistory.Handler.Interface
{
    public interface IGapUpHandler
    {
        Task<TickerSummary> Get(string symbol, string date, double percentageChange);
        Task<List<TickerSummary>> GetAll();
    }
}
