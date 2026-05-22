using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StockHistory.Handler.Interface;
using StockHistory.Model;

namespace StockHistory.Pages
{
    public class GapUpModel : PageModel
    {
        private IGapUpHandler _gapUpHandler;

        public List<TickerSummary> GapUpHistory { get; set; }
        public ReturnsModel ReturnsModel { get; set; }

        public GapUpModel(IGapUpHandler gapUpHandler)
        {
            _gapUpHandler = gapUpHandler;
        }
        public async Task<IActionResult> OnGet()
        {
            var response = await _gapUpHandler.GetAll();
            GapUpHistory = response;

            return Page();
            // return await Import();
        }

        private async Task<IActionResult> Import()
        {
            var testList = new List<Tuple<string, string, double>>();
            testList.Add(new Tuple<string, string, double>("SANA", "2025-01-08", 267.9));
            testList.Add(new Tuple<string, string, double>("ACCD", "2025-01-08", 105.4));
            testList.Add(new Tuple<string, string, double>("CURR", "2025-01-08", 95.0));
            testList.Add(new Tuple<string, string, double>("SILO", "2025-01-08", 78.9));
            testList.Add(new Tuple<string, string, double>("VIR", "2025-01-08", 59.1));
            testList.Add(new Tuple<string, string, double>("TPET", "2025-01-08", 57.5));
            testList.Add(new Tuple<string, string, double>("SLRX", "2025-01-13", 184.3));
            testList.Add(new Tuple<string, string, double>("PHIO", "2025-01-13", 146.2));
            testList.Add(new Tuple<string, string, double>("ATPC", "2025-01-13", 73.8));
            testList.Add(new Tuple<string, string, double>("NMHI", "2025-01-14", 143.4));
            testList.Add(new Tuple<string, string, double>("AIFF", "2025-01-14", 136.3));
            testList.Add(new Tuple<string, string, double>("HEES", "2025-01-14", 105.9));
            testList.Add(new Tuple<string, string, double>("ERNA", "2025-01-14", 65.0));
            testList.Add(new Tuple<string, string, double>("STAF", "2025-01-14", 62.2));
            testList.Add(new Tuple<string, string, double>("SVMH", "2025-01-15", 3833.3));
            testList.Add(new Tuple<string, string, double>("UVIX", "2025-01-15", 788.9));
            testList.Add(new Tuple<string, string, double>("SGBX", "2025-01-15", 248.2));
            testList.Add(new Tuple<string, string, double>("FAMI", "2025-01-15", 65.7));
            testList.Add(new Tuple<string, string, double>("OSTX", "2025-01-15", 62.3));
            testList.Add(new Tuple<string, string, double>("BMRA", "2025-01-16", 214.3));
            testList.Add(new Tuple<string, string, double>("WHLR", "2025-01-16", 73.6));
            testList.Add(new Tuple<string, string, double>("ADTX", "2025-01-16", 51.8));
            testList.Add(new Tuple<string, string, double>("PMAX", "2025-01-16", 50.6));
            testList.Add(new Tuple<string, string, double>("VS", "2025-01-17", 77.1));
            testList.Add(new Tuple<string, string, double>("NUKK", "2025-01-17", 63.2));
            testList.Add(new Tuple<string, string, double>("ZEO", "2025-01-17", 56.4));
            testList.Add(new Tuple<string, string, double>("ASST", "2025-01-21", 145.4));
            testList.Add(new Tuple<string, string, double>("HSDT", "2025-01-21", 65.1));
            testList.Add(new Tuple<string, string, double>("EONR", "2025-01-21", 52.0));
            testList.Add(new Tuple<string, string, double>("BLBX", "2025-01-22", 97.0));
            testList.Add(new Tuple<string, string, double>("NEHC", "2025-01-22", 52.5));
            testList.Add(new Tuple<string, string, double>("DGNX", "2025-01-23", 104.8));
            testList.Add(new Tuple<string, string, double>("VNCE", "2025-01-23", 86.4));
            testList.Add(new Tuple<string, string, double>("ALUR", "2025-01-24", 353.8));
            testList.Add(new Tuple<string, string, double>("ELAB", "2025-01-24", 100.0));
            testList.Add(new Tuple<string, string, double>("EVAX", "2025-01-24", 91.5));
            testList.Add(new Tuple<string, string, double>("STBX", "2025-01-24", 76.3));
            testList.Add(new Tuple<string, string, double>("ACON", "2025-01-24", 62.5));
            testList.Add(new Tuple<string, string, double>("GITS", "2025-01-27", 1986.3));
            testList.Add(new Tuple<string, string, double>("JG", "2025-01-27", 173.3));
            testList.Add(new Tuple<string, string, double>("AKRO", "2025-01-27", 118.7));
            testList.Add(new Tuple<string, string, double>("HOLO", "2025-01-27", 66.5));
            testList.Add(new Tuple<string, string, double>("DXF", "2025-01-28", 226.6));
            testList.Add(new Tuple<string, string, double>("SLXN", "2025-01-28", 108.6));
            testList.Add(new Tuple<string, string, double>("YIBO", "2025-01-28", 81.2));
            testList.Add(new Tuple<string, string, double>("BACK", "2025-01-28", 65.3));
            testList.Add(new Tuple<string, string, double>("TRIB", "2025-01-28", 60.5));
            testList.Add(new Tuple<string, string, double>("OCEA", "2025-01-29", 71.8));
            testList.Add(new Tuple<string, string, double>("SLXN", "2025-01-29", 60.7));
            testList.Add(new Tuple<string, string, double>("ACON", "2025-01-30", 29900.0));
            testList.Add(new Tuple<string, string, double>("CRKN", "2025-01-30", 12231.7));
            testList.Add(new Tuple<string, string, double>("TECX", "2025-01-30", 92.5));
            testList.Add(new Tuple<string, string, double>("AMOD", "2025-01-30", 77.3));
            testList.Add(new Tuple<string, string, double>("KZIA", "2025-01-30", 56.5));
            testList.Add(new Tuple<string, string, double>("TCTM", "2025-01-31", 115.4));
            testList.Add(new Tuple<string, string, double>("SGN", "2025-01-31", 87.1));
            testList.Add(new Tuple<string, string, double>("TDTH", "2025-01-31", 68.4));
            testList.Add(new Tuple<string, string, double>("NLSP", "2025-01-31", 53.0));
            testList.Add(new Tuple<string, string, double>("HCWB", "2025-02-03", 251.8));
            testList.Add(new Tuple<string, string, double>("UOKA", "2025-02-03", 136.9));
            testList.Add(new Tuple<string, string, double>("GHRS", "2025-02-03", 88.7));
            testList.Add(new Tuple<string, string, double>("BHAT", "2025-02-03", 64.0));
            testList.Add(new Tuple<string, string, double>("REBN", "2025-02-03", 51.5));
            testList.Add(new Tuple<string, string, double>("AZTR", "2025-02-04", 88.5));
            testList.Add(new Tuple<string, string, double>("QNTM", "2025-02-04", 83.7));
            testList.Add(new Tuple<string, string, double>("VLCN", "2025-02-04", 71.0));
            testList.Add(new Tuple<string, string, double>("EVAX", "2025-02-04", 63.8));
            testList.Add(new Tuple<string, string, double>("GCTK", "2025-02-04", 2549.1));
            testList.Add(new Tuple<string, string, double>("TNXP", "2025-02-05", 9242.5));
            testList.Add(new Tuple<string, string, double>("OGEN", "2025-02-05", 88.0));
            testList.Add(new Tuple<string, string, double>("KTTA", "2025-02-05", 74.5));
            testList.Add(new Tuple<string, string, double>("LIPO", "2025-02-06", 155.8));
            testList.Add(new Tuple<string, string, double>("MGOL", "2025-02-07", 111.8));
            testList.Add(new Tuple<string, string, double>("CYTH", "2025-02-07", 74.0));
            testList.Add(new Tuple<string, string, double>("CDT", "2025-02-07", 72.3));
            testList.Add(new Tuple<string, string, double>("BDRX", "2025-02-10", 117.7));
            testList.Add(new Tuple<string, string, double>("OCEA", "2025-02-10", 67.7));
            testList.Add(new Tuple<string, string, double>("PNBK", "2025-02-10", 62.8));
            testList.Add(new Tuple<string, string, double>("MGOL", "2025-02-10", 60.0));
            testList.Add(new Tuple<string, string, double>("DOMH", "2025-02-11", 69.3));
            testList.Add(new Tuple<string, string, double>("LIPO", "2025-02-11", 50.2));
            testList.Add(new Tuple<string, string, double>("XLO", "2025-02-12", 105.5));
            testList.Add(new Tuple<string, string, double>("NXU", "2025-02-12", 70.8));
            testList.Add(new Tuple<string, string, double>("TIVC", "2025-02-12", 64.0));
            testList.Add(new Tuple<string, string, double>("PEV", "2025-02-13", 126.3));
            testList.Add(new Tuple<string, string, double>("AMOD", "2025-02-13", 76.6));
            testList.Add(new Tuple<string, string, double>("MBRX", "2025-02-13", 64.3));
            testList.Add(new Tuple<string, string, double>("EDSA", "2025-02-13", 60.8));
            testList.Add(new Tuple<string, string, double>("JTAI", "2025-02-14", 126.0));
            testList.Add(new Tuple<string, string, double>("WRD", "2025-02-14", 108.1));
            testList.Add(new Tuple<string, string, double>("SRM", "2025-02-14", 103.9));
            testList.Add(new Tuple<string, string, double>("MBRX", "2025-02-14", 59.1));
            testList.Add(new Tuple<string, string, double>("VRPX", "2025-02-14", 55.1));
            testList.Add(new Tuple<string, string, double>("PRFX", "2025-02-18", 86.9));
            testList.Add(new Tuple<string, string, double>("KWE", "2025-02-18", 67.9));
            testList.Add(new Tuple<string, string, double>("SLDB", "2025-02-18", 65.8));
            testList.Add(new Tuple<string, string, double>("HCTI", "2025-02-18", 65.2));
            testList.Add(new Tuple<string, string, double>("EFOI", "2025-02-18", 51.2));
            testList.Add(new Tuple<string, string, double>("LYT", "2025-02-19", 99.1));
            testList.Add(new Tuple<string, string, double>("SINT", "2025-02-19", 87.2));
            testList.Add(new Tuple<string, string, double>("OSRH", "2025-02-19", 82.0));
            testList.Add(new Tuple<string, string, double>("WOK", "2025-02-20", 92.8));
            testList.Add(new Tuple<string, string, double>("APTO", "2025-02-20", 58.6));
            testList.Add(new Tuple<string, string, double>("MLGO", "2025-02-21", 172.2));
            testList.Add(new Tuple<string, string, double>("UPC", "2025-02-21", 81.9));
            testList.Add(new Tuple<string, string, double>("NAAS", "2025-02-21", 64.8));
            testList.Add(new Tuple<string, string, double>("OSRH", "2025-02-21", 50.7));
            testList.Add(new Tuple<string, string, double>("STEC", "2025-02-24", 279.8));
            testList.Add(new Tuple<string, string, double>("YYAI", "2025-02-24", 193.7));
            testList.Add(new Tuple<string, string, double>("RETO", "2025-02-24", 166.1));
            testList.Add(new Tuple<string, string, double>("PEPG", "2025-02-24", 90.5));
            testList.Add(new Tuple<string, string, double>("ATCH", "2025-02-24", 71.1));
            testList.Add(new Tuple<string, string, double>("ATPC", "2025-02-24", 59.2));
            testList.Add(new Tuple<string, string, double>("ONVO", "2025-02-25", 238.8));
            testList.Add(new Tuple<string, string, double>("FMTO", "2025-02-25", 125.1));
            testList.Add(new Tuple<string, string, double>("WAFU", "2025-02-25", 83.8));
            testList.Add(new Tuple<string, string, double>("BREA", "2025-02-25", 58.4));
            testList.Add(new Tuple<string, string, double>("ENVB", "2025-02-26", 160.2));
            testList.Add(new Tuple<string, string, double>("MULN", "2025-02-26", 109.8));
            testList.Add(new Tuple<string, string, double>("SYTA", "2025-02-26", 99.7));
            testList.Add(new Tuple<string, string, double>("TRNR", "2025-02-26", 64.3));
            testList.Add(new Tuple<string, string, double>("ULY", "2025-02-27", 101.0));
            testList.Add(new Tuple<string, string, double>("XNET", "2025-02-27", 63.5));
            testList.Add(new Tuple<string, string, double>("TRNR", "2025-02-27", 54.4));
            testList.Add(new Tuple<string, string, double>("NVVE", "2025-02-28", 81.2));
            testList.Add(new Tuple<string, string, double>("PMAX", "2025-02-28", 56.1));
            testList.Add(new Tuple<string, string, double>("BTOG", "2025-03-03", 421.8));
            testList.Add(new Tuple<string, string, double>("ACON", "2025-03-03", 115.2));
            testList.Add(new Tuple<string, string, double>("FTFT", "2025-03-03", 85.9));
            testList.Add(new Tuple<string, string, double>("MASS", "2025-03-04", 76.8));
            testList.Add(new Tuple<string, string, double>("UOKA", "2025-03-04", 51.1));
            testList.Add(new Tuple<string, string, double>("GV", "2025-03-05", 76.7));
            testList.Add(new Tuple<string, string, double>("ARBB", "2025-03-05", 70.6));
            testList.Add(new Tuple<string, string, double>("CMRX", "2025-03-05", 69.3));
            testList.Add(new Tuple<string, string, double>("AGMH", "2025-03-06", 89.2));
            testList.Add(new Tuple<string, string, double>("GV", "2025-03-06", 64.8));
            testList.Add(new Tuple<string, string, double>("PSTV", "2025-03-06", 62.9));
            testList.Add(new Tuple<string, string, double>("SUNE", "2025-03-07", 184.2));
            testList.Add(new Tuple<string, string, double>("BTOG", "2025-03-07", 57.1));
            testList.Add(new Tuple<string, string, double>("RDFN", "2025-03-10", 72.3));
            testList.Add(new Tuple<string, string, double>("CKPT", "2025-03-10", 65.2));
            testList.Add(new Tuple<string, string, double>("STSS", "2025-03-10", 56.1));
            testList.Add(new Tuple<string, string, double>("TRVI", "2025-03-10", 53.3));
            testList.Add(new Tuple<string, string, double>("AWH", "2025-03-11", 77.5));
            testList.Add(new Tuple<string, string, double>("TSVT", "2025-03-11", 75.7));
            testList.Add(new Tuple<string, string, double>("SYRS", "2025-03-11", 63.8));
            testList.Add(new Tuple<string, string, double>("ONDS", "2025-03-11", 62.3));
            testList.Add(new Tuple<string, string, double>("SNOA", "2025-03-11", 54.5));
            testList.Add(new Tuple<string, string, double>("VSTE", "2025-03-12", 75.4));
            testList.Add(new Tuple<string, string, double>("SPGC", "2025-03-13", 76.8));
            testList.Add(new Tuple<string, string, double>("BON", "2025-03-14", 118.8));
            testList.Add(new Tuple<string, string, double>("RDUS", "2025-03-14", 107.5));
            testList.Add(new Tuple<string, string, double>("NAOV", "2025-03-17", 75.4));
            testList.Add(new Tuple<string, string, double>("ANTE", "2025-03-17", 54.9));
            testList.Add(new Tuple<string, string, double>("SYRS", "2025-03-18", 80.2));
            testList.Add(new Tuple<string, string, double>("RGC", "2025-03-18", 52.0));
            testList.Add(new Tuple<string, string, double>("SAG", "2025-03-20", 65.9));
            testList.Add(new Tuple<string, string, double>("OPTN", "2025-03-20", 58.3));
            testList.Add(new Tuple<string, string, double>("WINT", "2025-03-20", 51.5));
            testList.Add(new Tuple<string, string, double>("ALUR", "2025-03-21", 69.7));
            testList.Add(new Tuple<string, string, double>("VVPR", "2025-03-21", 55.7));
            testList.Add(new Tuple<string, string, double>("IBO", "2025-03-21", 51.9));
            testList.Add(new Tuple<string, string, double>("IMTE", "2025-03-24", 133.4));
            testList.Add(new Tuple<string, string, double>("XHLD", "2025-03-24", 80.7));
            testList.Add(new Tuple<string, string, double>("MLGO", "2025-03-24", 59.5));
            testList.Add(new Tuple<string, string, double>("TGL", "2025-03-24", 54.3));
            testList.Add(new Tuple<string, string, double>("TNON", "2025-03-25", 340.6));
            testList.Add(new Tuple<string, string, double>("POAI", "2025-03-25", 88.3));
            testList.Add(new Tuple<string, string, double>("DATS", "2025-03-25", 71.8));
            testList.Add(new Tuple<string, string, double>("DM", "2025-03-25", 70.0));
            testList.Add(new Tuple<string, string, double>("ALMS", "2025-03-25", 51.0));
            testList.Add(new Tuple<string, string, double>("OSRH", "2025-03-26", 159.4));
            testList.Add(new Tuple<string, string, double>("PTPI", "2025-03-26", 142.2));
            testList.Add(new Tuple<string, string, double>("SURG", "2025-03-26", 73.9));
            testList.Add(new Tuple<string, string, double>("BLNE", "2025-03-26", 58.0));
            testList.Add(new Tuple<string, string, double>("LYT", "2025-03-27", 124.6));
            testList.Add(new Tuple<string, string, double>("GTEC", "2025-03-27", 72.5));
            testList.Add(new Tuple<string, string, double>("DRMA", "2025-03-27", 63.0));
            testList.Add(new Tuple<string, string, double>("PRTG", "2025-03-28", 153.7));
            testList.Add(new Tuple<string, string, double>("LXRX", "2025-03-28", 88.4));
            testList.Add(new Tuple<string, string, double>("DBVT", "2025-03-28", 54.2));
            testList.Add(new Tuple<string, string, double>("TWG", "2025-03-28", 52.5));
            testList.Add(new Tuple<string, string, double>("ICCT", "2025-03-31", 146.3));
            testList.Add(new Tuple<string, string, double>("CORT", "2025-03-31", 73.8));
            testList.Add(new Tuple<string, string, double>("CTOR", "2025-03-31", 50.4));
            testList.Add(new Tuple<string, string, double>("GRI", "2025-04-01", 191.6));
            testList.Add(new Tuple<string, string, double>("BIAF", "2025-04-01", 165.3));
            testList.Add(new Tuple<string, string, double>("RSLS", "2025-04-01", 130.2));
            testList.Add(new Tuple<string, string, double>("SATX", "2025-04-01", 65.0));
            testList.Add(new Tuple<string, string, double>("IBO", "2025-04-01", 56.3));
            testList.Add(new Tuple<string, string, double>("NMAX", "2025-04-01", 50.9));
            testList.Add(new Tuple<string, string, double>("IBG", "2025-04-02", 206.4));
            testList.Add(new Tuple<string, string, double>("DGLY", "2025-04-02", 181.5));
            testList.Add(new Tuple<string, string, double>("CNTM", "2025-04-02", 70.1));
            testList.Add(new Tuple<string, string, double>("QNRX", "2025-04-02", 60.7));
            testList.Add(new Tuple<string, string, double>("SBFM", "2025-04-02", 58.2));
            testList.Add(new Tuple<string, string, double>("PTIX", "2025-04-03", 136.5));
            testList.Add(new Tuple<string, string, double>("NIVF", "2025-04-03", 68.1));
            testList.Add(new Tuple<string, string, double>("ATPC", "2025-04-03", 58.9));
            testList.Add(new Tuple<string, string, double>("IBO", "2025-04-04", 122.0));
            testList.Add(new Tuple<string, string, double>("AREB", "2025-04-04", 102.0));
            testList.Add(new Tuple<string, string, double>("JNVR", "2025-04-07", 256.8));
            testList.Add(new Tuple<string, string, double>("BJDX", "2025-04-07", 133.7));
            testList.Add(new Tuple<string, string, double>("CHSN", "2025-04-07", 118.9));
            testList.Add(new Tuple<string, string, double>("SUNE", "2025-04-07", 108.7));
            testList.Add(new Tuple<string, string, double>("MESA", "2025-04-07", 60.5));
            testList.Add(new Tuple<string, string, double>("NAOV", "2025-04-08", 179.9));
            testList.Add(new Tuple<string, string, double>("BTOG", "2025-04-08", 72.2));
            testList.Add(new Tuple<string, string, double>("GLXG", "2025-04-08", 71.3));
            testList.Add(new Tuple<string, string, double>("NXU", "2025-04-08", 66.1));
            testList.Add(new Tuple<string, string, double>("VERO", "2025-04-09", 248.3));
            testList.Add(new Tuple<string, string, double>("XXII", "2025-04-09", 128.6));
            testList.Add(new Tuple<string, string, double>("PHIO", "2025-04-09", 111.9));
            testList.Add(new Tuple<string, string, double>("RSLS", "2025-04-10", 94.9));
            testList.Add(new Tuple<string, string, double>("STSS", "2025-04-10", 87.9));
            testList.Add(new Tuple<string, string, double>("KTTA", "2025-04-10", 70.6));
            testList.Add(new Tuple<string, string, double>("PRFX", "2025-04-10", 54.4));
            testList.Add(new Tuple<string, string, double>("MSPR", "2025-04-11", 152.3));
            testList.Add(new Tuple<string, string, double>("BON", "2025-04-11", 74.5));
            testList.Add(new Tuple<string, string, double>("STSS", "2025-04-11", 58.5));
            testList.Add(new Tuple<string, string, double>("XAGE", "2025-04-14", 139.8));
            testList.Add(new Tuple<string, string, double>("BULL", "2025-04-14", 108.6));
            testList.Add(new Tuple<string, string, double>("STSS", "2025-04-14", 74.4));
            testList.Add(new Tuple<string, string, double>("MURA", "2025-04-15", 123.3));
            testList.Add(new Tuple<string, string, double>("SNYR", "2025-04-15", 117.3));
            testList.Add(new Tuple<string, string, double>("TGL", "2025-04-16", 77.9));
            testList.Add(new Tuple<string, string, double>("ICAD", "2025-04-16", 64.5));

            var tickerSummary = new List<TickerSummary>();
            foreach (var item in testList)
            {
                var response = await _gapUpHandler.Get(item.Item1, item.Item2, item.Item3);
                tickerSummary.Add(response);
                await Task.Delay(TimeSpan.FromSeconds(12));
            }


            return new JsonResult(tickerSummary);
        }
    }
}
