using Microsoft.AspNetCore.Mvc;

namespace GarmentSalePoint.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            return View();
        }
    }
}
