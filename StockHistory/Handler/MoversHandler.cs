using StockHistory.Client.Interface;
using StockHistory.Handler.Interface;
using StockHistory.Manager.Interface;
using StockHistory.Model;

namespace StockHistory.Handler
{
    public class MoversHandler : IMoversHandler
    {
        private readonly IMoversClient _moversClient;
        private readonly IStockHistoryManager _stockHistoryManager;
        public MoversHandler(IMoversClient moversClient,
            IStockHistoryManager stockHistoryManager)
        {
            _moversClient = moversClient;
            _stockHistoryManager = stockHistoryManager;
        }

        public static bool IsPreMarket()
        {

            var easternTime = GetMarketTime();

            var preMarketStart = new TimeSpan(4, 0, 0);   // 4:00 AM
            var regularMarketStart = new TimeSpan(9, 30, 0); // 9:30 AM

            var currentTime = easternTime.TimeOfDay;

            return currentTime >= preMarketStart && currentTime < regularMarketStart;
        }

        public static bool IsRegularMarketHours()
        {
            var easternTime = GetMarketTime();

            var marketOpen = new TimeSpan(9, 30, 0); // 9:30 AM
            var marketClose = new TimeSpan(16, 0, 0); // 4:00 PM

            var currentTime = easternTime.TimeOfDay;

            return currentTime >= marketOpen && currentTime < marketClose;
        }

        private static DateTime GetMarketTime()
        {
            var isWindows = System.Runtime.InteropServices.RuntimeInformation
                .IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);

            var timeZoneId = isWindows ? "Eastern Standard Time" : "America/New_York";
            var easternZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var easternTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, easternZone);
            return easternTime;
        }

        public async Task<List<MoversStats>> GetMoversStats()
        {
            var movers = await _moversClient.GetMovers();
            if (movers != null && movers.Any())
            {
                var symbols = string.Join(",", movers.Select(x => x.symbol));
                var moversStats = new List<MoversStats>();
                var response = await _moversClient.GetQuote(symbols);

                if (response != null)
                {
                    foreach (var mover in response)
                    {
                        var moverStat = new MoversStats
                        {
                            yearHigh = mover.yearHigh,
                            yearLow = mover.yearLow,
                            exchange = mover.exchange
                        };

                        if (IsPreMarket())
                        {
                            moverStat.pmPrice = mover.price;
                            moverStat.pmChange = mover.change;
                            moverStat.pmChangePercentage = mover.changesPercentage;
                            moverStat.pmVolume = mover.volume;
                        }
                        else if (IsRegularMarketHours())
                        {
                            moverStat.price = mover.price;
                            moverStat.change = mover.change;
                            moverStat.changePercentage = mover.changesPercentage;
                            moverStat.dayHigh = mover.dayHigh;
                            moverStat.dayLow = mover.dayLow;
                            moverStat.open = mover.open;

                            var priceDistribution = await _stockHistoryManager.GetStockHistory(mover.symbol);
                            // priceDistribution.openHighReturns.Where(x=>x.intervals.)
                        }
                        moversStats.Add(moverStat);
                    }
                }
                return moversStats;
            }
            return new List<MoversStats>();
        }
    }
}
