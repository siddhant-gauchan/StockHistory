using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using StockHistory.Helper.Interface;
using StockHistory.Model;
using StockHistory.Repository.Interface;

namespace StockHistory.Repository
{
    public class TickerSummaryRepository : ITickerSummaryRepository
    {
        private readonly IDatabaseHelper _databaseHelper;
        public TickerSummaryRepository(IDatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
        }
        public int Insert(TickerSummary tickerSummary)
        {
            var query = @"INSERT INTO GapUpHistory(Symbol, Date,Open,High,Low,Close,Volume,PreMarketPrice,AfterHourPrice,ChangePercentage) 
                                            VALUES(@symbol,@date,@open,@high,@low,@close,@volume,@premarketprice,@afterhourprice,@changePercentage)";
            var parameters = new Dictionary<string, object>
            {
                { "@symbol",tickerSummary.Symbol.ToUpper()},
                {"@date", tickerSummary.Date},
                {"@open",tickerSummary.Open },
                {"@high",tickerSummary.High },
                {"@low",tickerSummary.Low },
                {"@close",tickerSummary.Close },
                {"@volume",tickerSummary.Volume },
                {"@premarketprice",tickerSummary.PmPrice },
                {"@afterhourprice",tickerSummary.AhPrice },
                {"@changePercentage", tickerSummary.percentageChange }

            };
            return _databaseHelper.ExecuteQuery(query, parameters);
        }

        public List<TickerSummary> GetAll()
        {
            var query = @"SELECT * FROM GapUpHistory";

            Func<SqliteDataReader, TickerSummary> mapStock = reader => new TickerSummary
            {
                
                Symbol = reader.GetString(0),
                Date = reader.GetDateTime(1),
                Open = reader.GetDecimal(2),
                High = reader.GetDecimal(3),
                Low = reader.GetDecimal(4),
                Close = reader.GetDecimal(5),
                Volume = reader.GetDouble(6),
                PmPrice = reader.GetDecimal(7),
                AhPrice = reader.GetDecimal(8),
                percentageChange = reader.GetDouble(9)
            };

            var result = _databaseHelper.QueryList<TickerSummary>(query,mapStock,null);
            return result;
        }
    }
}
