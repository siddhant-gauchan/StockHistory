using StockHistory.Enum;

namespace StockHistory.Helper.Interface
{
    public interface IHttpHelper
    {
        Task<T> GetResponse<T>(string url, Provider provider);

    }
}
