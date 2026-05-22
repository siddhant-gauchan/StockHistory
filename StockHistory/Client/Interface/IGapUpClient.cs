using StockHistory.Model;

namespace StockHistory.Client.Interface
{
    public interface IGapUpClient
    {
        Task<TickerSummary> GetTickerSummary(string symbol, string date);
    }
}
