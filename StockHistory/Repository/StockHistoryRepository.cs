using StockHistory.Helper.Interface;
using StockHistory.Model;
using StockHistory.Repository.Interface;
using Newtonsoft.Json;

namespace StockHistory.Repository
{
    public class StockHistoryRepository : IStockHistoryRepository
    {
        private readonly IDatabaseHelper _databaseHelper;
        public StockHistoryRepository(IDatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }
        public StockHistoryModel Get(string symbol)
        {
            var query = @"SELECT history FROM stock_history WHERE symbol = @symbol";
            var parameters = new Dictionary<string, object>
            {
                { "@symbol",symbol.ToUpper()}
            };
            var result = _databaseHelper.ExecuteScalar<StockHistoryModel>(query, parameters);
            return result;
        }

        public StockHistoryData GetData(string symbol)
        {
            var query = @"SELECT history FROM stock_history WHERE symbol = @symbol";
            var parameters = new Dictionary<string, object>
            {
                { "@symbol",symbol.ToUpper()}
            };
            var result = _databaseHelper.ExecuteScalar<StockHistoryData>(query, parameters);
            return result;
        }

        public int Insert(StockHistoryModel stockHistoryModel)
        {
            var query = @"INSERT INTO stock_history(symbol, history) VALUES(@symbol,@history)";
            var parameters = new Dictionary<string, object>
            {
                { "@symbol",stockHistoryModel.symbol.ToUpper()},
                {"@history", JsonConvert.SerializeObject(stockHistoryModel) }
            };
            return _databaseHelper.ExecuteQuery(query, parameters);

        }

        public int Update(StockHistoryModel stockHistoryModel)
        {
            var query = @"UPDATE  stock_history SET history= @history   WHERE symbol =@symbol";
            var parameters = new Dictionary<string, object>
            {
                { "@symbol",stockHistoryModel.symbol.ToUpper()},
                {"@history", JsonConvert.SerializeObject(stockHistoryModel) }
            };
            return _databaseHelper.ExecuteQuery(query, parameters);

        }
    }
}
