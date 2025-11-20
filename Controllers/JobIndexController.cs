using Microsoft.AspNetCore.Mvc;

namespace JobSites.Controllers
{
    public class JobIndexController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
