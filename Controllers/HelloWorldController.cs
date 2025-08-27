using Microsoft.AspNetCore.Mvc;


namespace demoASP.Controllers
{
    public class HelloWorldController : Controller
    {
        // GET: HelloWorldController
        public IActionResult Index()
        {
            return View();
        }

        // GET : Welcom
        public IActionResult Welcome(string nom, int age) 
        {
            return View();
        }

    }
}
