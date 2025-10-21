using Microsoft.AspNetCore.Mvc;

namespace Cinema_Dashboard.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


    }
}
