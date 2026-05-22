using StockHistory.Model;

namespace StockHistory.Handler.Interface
{
    public interface IMoversHandler
    {
        Task<List<MoversStats>> GetMoversStats();
    }
}
