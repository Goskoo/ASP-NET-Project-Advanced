using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.Areas.Admin.Controllers
{
    public class HomeController : AdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}