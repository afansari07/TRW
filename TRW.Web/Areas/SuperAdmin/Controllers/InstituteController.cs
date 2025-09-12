using Microsoft.AspNetCore.Mvc;

namespace TRW.Web.Areas.SuperAdmin.Controllers;

public class InstituteController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
