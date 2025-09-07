using Microsoft.AspNetCore.Mvc;

namespace MunicipalServicesApp.Controllers
{
    public class EventsController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Local Events and Announcements";
            return View();
        }
    }
}
