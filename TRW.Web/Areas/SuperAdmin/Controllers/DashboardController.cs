using Microsoft.AspNetCore.Mvc;

namespace TRW.Web.Area.SuperAdmin.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
