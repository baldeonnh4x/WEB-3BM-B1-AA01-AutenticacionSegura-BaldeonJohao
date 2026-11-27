using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.ViewModels;

namespace WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}

