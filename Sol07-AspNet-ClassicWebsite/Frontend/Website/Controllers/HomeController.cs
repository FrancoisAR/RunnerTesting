using System.Web.Mvc;
using Website.Services;

namespace Website.Controllers
{
    /// <summary>Sample controller exercising the legacy System.Web / IIS MVC 5 stack (net48).</summary>
    public class HomeController : Controller
    {
        private readonly GreetingService _greetingService = new GreetingService();

        public ActionResult Index()
        {
            ViewBag.Greeting = _greetingService.Greet("Website");
            return View();
        }
    }
}
