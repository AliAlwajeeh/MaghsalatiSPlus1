// ›Ì: Controllers/HomeController.cs

using Microsoft.AspNetCore.Mvc;
using MaghsalatiSPlus.WebMVC.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MaghsalatiSPlus.WebMVC.Controllers
{
    // ·« ÌÊÃœ [Authorize] Â‰«
    public class HomeController : Controller
    {
        private readonly ApiClientService _apiService;

        public HomeController(ApiClientService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            // »„« √‰Â ·« ÌÊÃœ „” Œœ„ „”Ã·° ·‰ ‰ „ﬂ‰ „‰ Ã·» «·ÿ·»« 
            // ·–« ”‰⁄—÷ ﬁ«∆„… ›«—€… „ƒﬁ «
            var emptyOrderList = new List<OrderViewModel>();
            return View(emptyOrderList);
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}