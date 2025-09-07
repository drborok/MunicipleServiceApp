using Microsoft.AspNetCore.Mvc;

namespace MunicipalServicesApp.Controllers
{
    public class StatusController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Title = "Service Request Status";
            return View();
        }
    }
}
