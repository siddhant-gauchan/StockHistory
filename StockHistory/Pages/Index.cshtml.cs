using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StockHistory.Client.Interface;
using StockHistory.Model;
using StockHistory.Repository.Interface;

namespace StockHistory.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IStockHistoryRepository _stockHistoryRepository;
        private readonly IStockHistoryClient _stockHistoryClient;
        public StockHistoryModel StockHistory { get; set; }
        bool _updateDB;
        private string _symbol;

        public IndexModel(ILogger<IndexModel> logger,
            IStockHistoryRepository stockHistoryRepository,
            IStockHistoryClient stockHistoryClient)
        {
            _logger = logger;
            _stockHistoryRepository = stockHistoryRepository;
            _stockHistoryClient = stockHistoryClient;
            StockHistory = new StockHistoryModel();
        }

        public async Task<IActionResult> OnGet(string symbol, int volume, int gapup, int change)
        {
            _symbol = symbol;
            if (string.IsNullOrEmpty(symbol))
            {
                return Page();
            }

            var result = _stockHistoryRepository.Get(symbol);

            if (result != null)
            {
                StockHistory = result;
                StockHistory.GapUpSelected = gapup;
                StockHistory.VolumeSelected = volume;
                StockHistory.symbol = symbol;
                if (volume != -1)
                {
                    StockHistory.historical = result.historical.Where(x => x.Volume >= volume).ToList();

                }
                if (gapup != -1)
                {
                    StockHistory.historical = result.historical.Where(x => x.GapUpPercentage >= gapup).ToList();

                }
                if (volume != -1 && gapup != -1)
                {
                    StockHistory.historical = result.historical.Where(x => x.GapUpPercentage >= gapup && x.Volume > volume).ToList();
                }
                PriceDistribution(StockHistory);

                var lastRecordSaved = DateTimeOffset.Parse(StockHistory.historical.OrderByDescending(x => Convert.ToDateTime(x.DateTime)).ToList().FirstOrDefault().DateTime);
                _updateDB = lastRecordSaved < DateTime.Today ? true : false;

                if (!_updateDB)
                {
                    return Page();
                }

            }
            var stockHistory = await _stockHistoryClient.GetHistoricalPrice(symbol);
            try
            {
                var records = stockHistory.historical.OrderBy(x => Convert.ToDateTime(x.DateTime)).ToList();
                // Calculate percentage change from close to next open for each day
                for (int i = 0; i < records.Count - 1; i++)
                {
                    decimal currentClose = records[i].Close;
                    decimal nextOpen = records[i + 1].Open;
                    decimal nextClose = records[i + 1].Close;
                    decimal changePercent = currentClose != 0 ?((nextOpen - currentClose) / currentClose) * 100:0;
                    decimal dailygainLossPercent = currentClose !=0 ? ((nextClose - currentClose) / currentClose) * 100: 0;
                    records[i + 1].GapUpPercentage = Math.Round(changePercent, 2);
                    records[i + 1].GainLossPercentage = Math.Round(dailygainLossPercent, 2);
                }
                StockHistory = new StockHistoryModel();
                StockHistory.historical = records;
                StockHistory.symbol = symbol;
                PriceDistribution(stockHistory);

                if (_updateDB)
                {
                    _stockHistoryRepository.Update(StockHistory);
                }
                else
                {
                    _stockHistoryRepository.Insert(StockHistory);
                }

                return Page();
            }
            catch (HttpRequestException ex)
            {
                // Handle exception
                return StatusCode(500, $"Request exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        private void PriceDistribution(StockHistoryModel? stockHistory)
        {
            StockHistory.OpenHighReturns = new List<PriceDistribution>();
            StockHistory.OpenCloseRturns = new List<PriceDistribution>();
            decimal cumulativeProbability = 0;
            var totalcount = StockHistory.historical.Count();
            var count1 = stockHistory.historical.Count(x => x.OpenHighReturns < -50);
            var volume1 = StockHistory.historical.Where(x => x.OpenHighReturns < -50).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;
            var date1 = StockHistory.historical.Where(x => x.OpenHighReturns < -50).OrderByDescending(x => x.Volume).FirstOrDefault()?.DateTime;
            var count2 = stockHistory.historical.Count(x => x.OpenHighReturns > 300);
            var volume2 = stockHistory.historical.Where(x => x.OpenHighReturns > 300).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;
            var date2 = stockHistory.historical.Where(x => x.OpenHighReturns > 300).OrderByDescending(x => x.Volume).FirstOrDefault()?.DateTime;


            decimal probablity1 = ((decimal)count1 / totalcount);
            decimal probablity2 = ((decimal)count2 / totalcount);
            cumulativeProbability = probablity1 + cumulativeProbability;
            StockHistory.OpenHighReturns.Add(new PriceDistribution { frequency = count1, interval = "<-50%", volume = volume1, date=date1, probablity = probablity1, cumulativeProbability = cumulativeProbability });

            for (int i = 0; i < StockHistory.intervals.Count - 1; i++)
            {
                string intervalLabel = $"{StockHistory.intervals[i]}% to {StockHistory.intervals[i + 1]}%";
                int count = StockHistory.historical.Count(x => x.OpenHighReturns >= StockHistory.intervals[i] && x.OpenHighReturns < StockHistory.intervals[i + 1]);
                var volume = StockHistory.historical.Where(x => x.OpenHighReturns >= StockHistory.intervals[i] && x.OpenHighReturns < StockHistory.intervals[i + 1]).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;
                var date = StockHistory.historical.Where(x => x.OpenHighReturns >= StockHistory.intervals[i] && x.OpenHighReturns < StockHistory.intervals[i + 1]).OrderByDescending(x => x.Volume).FirstOrDefault()?.DateTime;
                decimal probablity = ((decimal)count / totalcount);
                cumulativeProbability = probablity + cumulativeProbability;
                StockHistory.OpenHighReturns.Add(new PriceDistribution { interval = intervalLabel, frequency = count, volume = volume,date=date, probablity = probablity, cumulativeProbability = cumulativeProbability });
            }
            cumulativeProbability = probablity2 + cumulativeProbability;
            StockHistory.OpenHighReturns.Add(new PriceDistribution { frequency = count2, interval = ">300%", volume = volume2, date=date2, probablity = probablity2, cumulativeProbability = cumulativeProbability });


            decimal cumulativeProbabilityoc = 0;

            var count1oc = stockHistory.historical.Count(x => x.OpenCloseRturns < -50);
            var volume1oc = StockHistory.historical.Where(x => x.OpenCloseRturns < -50).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;
            var count2oc = stockHistory.historical.Count(x => x.OpenCloseRturns > 300);
            var volume2oc = StockHistory.historical.Where(x => x.OpenCloseRturns > 300).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;


            decimal probablity1oc = ((decimal)count1oc / totalcount);
            decimal probablity2oc = ((decimal)count2oc / totalcount);
            cumulativeProbabilityoc = probablity1oc + cumulativeProbabilityoc;
            StockHistory.OpenCloseRturns.Add(new PriceDistribution { frequency = count1oc, interval = "<-50%", volume = volume1oc, probablity = probablity1oc, cumulativeProbability = cumulativeProbabilityoc });

            for (int i = 0; i < StockHistory.intervals.Count - 1; i++)
            {
                string intervalLabel = $"{StockHistory.intervals[i]}% to {StockHistory.intervals[i + 1]}%";
                int count = StockHistory.historical.Count(x => x.OpenCloseRturns > StockHistory.intervals[i] && x.OpenCloseRturns <= StockHistory.intervals[i + 1]);
                var volume = StockHistory.historical.Where(x => x.OpenCloseRturns > StockHistory.intervals[i] && x.OpenCloseRturns <= StockHistory.intervals[i + 1]).OrderByDescending(x => x.Volume).FirstOrDefault()?.Volume;
                decimal probablity = ((decimal)count / totalcount);

                cumulativeProbabilityoc = probablity + cumulativeProbabilityoc;
                StockHistory.OpenCloseRturns.Add(new PriceDistribution { interval = intervalLabel, frequency = count, volume = volume, probablity = probablity, cumulativeProbability = cumulativeProbabilityoc });
            }
            cumulativeProbabilityoc = probablity2oc + cumulativeProbabilityoc;
            StockHistory.OpenCloseRturns.Add(new PriceDistribution { frequency = count2oc, interval = ">300%", volume = volume2oc, probablity = probablity2oc, cumulativeProbability = cumulativeProbabilityoc });
            var openCloseStats = StockHistory.historical.Select(r => r.OpenCloseRturns).ToList();

            var stats = CalculateStatistics2(openCloseStats);
            StockHistory.OpenCloseStats = new StatsModel
            {
                Mean = stats.Mean,
                Median = stats.Median,
                Mode = stats.Mode,
                Range = stats.Range,
                StdDeviation = stats.StdDev
            };

            var openHighList = StockHistory.historical.Select(r => r.OpenHighDiff).ToList();

            var openHighstats = CalculateStatistics2(openHighList);
            StockHistory.OpenHighStats = new StatsModel
            {
                Mean = openHighstats.Mean,
                Median = openHighstats.Median,
                Mode = openHighstats.Mode,
                Range = openHighstats.Range,
                StdDeviation = openHighstats.StdDev
            };

        }

        public async Task<IActionResult> OnGetStockStat(int id, string symbol)
        {
            var stockData = _stockHistoryRepository.Get(symbol);
            if (stockData == null)
            {
                return NotFound();
            }

            var records = stockData.historical.OrderByDescending(x => Convert.ToInt64(x.Volume)).ToList();
            List<decimal> openLowDiffs = new List<decimal>();
            List<decimal> openHighDiffs = new List<decimal>();
            int topN;
            DateTime today = DateTime.Today;
            int strongCloseCount = 0;
            int closedAboveLowCount = 0;
            // Determine the records based on the strategy
            switch (id)
            {
                case (int)Strat.Top20Volume:
                    topN = 20;
                    var top20Volume = records.Take(topN);
                    openLowDiffs = top20Volume.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = top20Volume.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = top20Volume.Count(r => r.StrongClose);
                    closedAboveLowCount = top20Volume.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Top50Volume:
                    topN = 50;
                    var top50Volume = records.Take(topN);
                    openLowDiffs = top50Volume.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = top50Volume.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = top50Volume.Count(r => r.StrongClose);
                    closedAboveLowCount = top50Volume.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.To20OpenHighDiff:
                    var top20OpenHighDiff = records.OrderByDescending(r => r.OpenHighDiff).Take(20);
                    openHighDiffs = top20OpenHighDiff.Select(r => r.OpenHighDiff).ToList();
                    openLowDiffs = top20OpenHighDiff.Select(r => r.OpenLowDiff).ToList();
                    strongCloseCount = top20OpenHighDiff.Count(r => r.StrongClose);
                    closedAboveLowCount = top20OpenHighDiff.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Top50OpenHighDiff:
                    var top50OpenHighDiff = records.OrderByDescending(r => r.OpenHighDiff).Take(50);
                    openHighDiffs = top50OpenHighDiff.Select(r => r.OpenHighDiff).ToList();
                    openLowDiffs = top50OpenHighDiff.Select(r => r.OpenLowDiff).ToList();
                    strongCloseCount = top50OpenHighDiff.Count(r => r.StrongClose);
                    closedAboveLowCount = top50OpenHighDiff.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Last7TradingDays:
                    var last7Days = records
                        .Where(r => DateTime.Parse(r.DateTime) >= GetLastWeekday(today, 7))
                        .ToList();
                    openLowDiffs = last7Days.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = last7Days.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = last7Days.Count(r => r.StrongClose);
                    closedAboveLowCount = last7Days.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Last30TradingDays:
                    var last30Days = records
                        .Where(r => DateTime.Parse(r.DateTime) >= GetLastWeekday(today, 30))
                        .ToList();
                    openLowDiffs = last30Days.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = last30Days.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = last30Days.Count(r => r.StrongClose);
                    closedAboveLowCount = last30Days.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Last60TradingDays:
                    var last60Days = records
                        .Where(r => DateTime.Parse(r.DateTime) >= GetLastWeekday(today, 60))
                        .ToList();
                    openLowDiffs = last60Days.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = last60Days.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = last60Days.Count(r => r.StrongClose);
                    closedAboveLowCount = last60Days.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Top20OpenLowDiff:
                    var top20OpenLowDiff = records.OrderByDescending(r => r.OpenLowDiff).Take(20);
                    openLowDiffs = top20OpenLowDiff.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = top20OpenLowDiff.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = top20OpenLowDiff.Count(r => r.StrongClose);
                    closedAboveLowCount = top20OpenLowDiff.Count(r => r.Close > r.Low);
                    break;

                case (int)Strat.Top50OpenLowDiff:
                    var top50OpenLowDiff = records.OrderByDescending(r => r.OpenLowDiff).Take(50);
                    openLowDiffs = top50OpenLowDiff.Select(r => r.OpenLowDiff).ToList();
                    openHighDiffs = top50OpenLowDiff.Select(r => r.OpenHighDiff).ToList();
                    strongCloseCount = top50OpenLowDiff.Count(r => r.StrongClose);
                    closedAboveLowCount = top50OpenLowDiff.Count(r => r.Close > r.Low);
                    break;

                default:
                    return BadRequest("Invalid strategy ID");
            }


            // Calculate statistics for OpenLowDiff and OpenHighDiff if available
            var openLowStats = openLowDiffs.Any() ? CalculateStatistics(openLowDiffs) : (0m, 0m, 0m, 0m);
            var openHighStats = openHighDiffs.Any() ? CalculateStatistics(openHighDiffs) : (0m, 0m, 0m, 0m);

            var result = new
            {
                MeanLow = openLowStats.Item1,
                MedianLow = openLowStats.Item2,
                ModeLow = openLowStats.Item3,
                RangeLow = openLowStats.Item4,
                MeanHigh = openHighStats.Item1,
                MedianHigh = openHighStats.Item2,
                ModeHigh = openHighStats.Item3,
                RangeHigh = openHighStats.Item4,
                StrongCloseCount = strongCloseCount,
                ClosedAboveLowCount = closedAboveLowCount
            };

            return new JsonResult(result);
        }
        private DateTime GetLastWeekday(DateTime startDate, int days)
        {
            int weekdays = 0;
            DateTime currentDate = startDate;

            while (weekdays < days)
            {
                currentDate = currentDate.AddDays(-1);
                if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    weekdays++;
                }
            }

            return currentDate;
        }

        private (decimal Mean, decimal Median, decimal Mode, decimal Range) CalculateStatistics(List<decimal> values)
        {
            if (values == null || values.Count == 0)
            {
                return (0, 0, 0, 0);
            }

            // Mean
            decimal mean = values.Average();

            // Median
            int count = values.Count;
            var sortedValues = values.OrderBy(n => n).ToList();
            decimal median = (count % 2 == 0)
                ? (sortedValues[count / 2 - 1] + sortedValues[count / 2]) / 2
                : sortedValues[count / 2];

            // Mode
            var groupedValues = values.GroupBy(v => v)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ThenBy(g => g.Value)
                .ToList();
            decimal mode = groupedValues.First().Value;

            // Range
            decimal range = sortedValues.Max() - sortedValues.Min();

            return (mean, median, mode, range);
        }

        private (decimal Mean, decimal Median, decimal Mode, decimal Range, decimal StdDev) CalculateStatistics2(List<decimal> values)
        {
            if (values == null || values.Count == 0)
            {
                return (0, 0, 0, 0, 0);
            }
           // decimal sum = values.Sum();
            // Mean
            decimal mean =Math.Round(values.Average(),2);

            // Median
            int count = values.Count;
            var sortedValues = values.OrderBy(n => n).ToList();
            decimal median = (count % 2 == 0)
                ? (sortedValues[count / 2 - 1] + sortedValues[count / 2]) / 2
                : sortedValues[count / 2];
            

            // Mode
            var groupedValues = values.GroupBy(v => v)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ThenBy(g => g.Value)
                .ToList();
            decimal mode = Math.Round(groupedValues.First().Value,2);

            // Range
            decimal range = Math.Round(sortedValues.Max() - sortedValues.Min(),2);

            // Standard Deviation (Population)
            double variance = (double)values
                .Select(v => (v - mean) * (v - mean))
                .Average();
            decimal stdDev = Math.Round((decimal)Math.Sqrt(variance),2);

            return (mean, median, mode, range, stdDev);
        }
    }

}