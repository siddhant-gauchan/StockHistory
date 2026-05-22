using StockHistory.Model;

namespace StockHistory.Client.Interface
{
    public interface IMoversClient
    {
        Task<List<Movers>> GetMovers();
        Task<List<Movers>> GetQuote(string symbols);
    }
}
