using Microsoft.AspNetCore.Mvc;

namespace JobSites.Controllers
{
    public class JobNetController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Search()
        {
            return View();
        }

        public IActionResult Details(string q)
        {
            ViewBag.q = q;
            try
            {

            }
            catch (Exception)
            {

            }
            return View();
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
