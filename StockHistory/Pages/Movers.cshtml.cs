using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StockHistory.Handler.Interface;
using StockHistory.Model;

namespace StockHistory.Pages
{
    public class MoversModel : PageModel
    {
        public List<MoversStats> Movers { get; set; }

        private readonly IMoversHandler _moversHandler;
        public MoversModel(IMoversHandler moversHandler)
        {
            _moversHandler = moversHandler;
        }
       
        public async Task<IActionResult> OnGet()
        {
            var response = await _moversHandler.GetMoversStats();

            Movers = response;
            return Page();
        }
    }
}
