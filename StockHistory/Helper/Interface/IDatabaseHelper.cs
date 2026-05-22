using Microsoft.Data.Sqlite;
using StockHistory.Model;

namespace StockHistory.Helper.Interface
{
    public interface IDatabaseHelper
    {
        int ExecuteQuery(string query, Dictionary<string, object> parameters);
        T ExecuteScalar<T>(string query, Dictionary<string, object> parameters);
       // T ExecuteScalar<T>(string query);
        List<T> QueryList<T>(string sql,Func<SqliteDataReader, T> map,params SqliteParameter[] parameters);
    }
}
