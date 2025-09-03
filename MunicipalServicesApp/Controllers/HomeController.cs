using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly GamificationService _game;
        private static User DemoUser = new User { Name = "Citizen001" };

        public HomeController(GamificationService game)
        {
            _game = game;
        }

        public IActionResult Index()
        {
            ViewBag.User = DemoUser;
            ViewBag.Badges = _game.GetAllBadges();

            int nextThreshold = int.MaxValue;
            foreach (var b in _game.GetAllBadges())
                if (b.ThresholdPoints > DemoUser.TotalPoints && b.ThresholdPoints < nextThreshold)
                    nextThreshold = b.ThresholdPoints;

            ViewBag.NextThreshold = nextThreshold == int.MaxValue ? DemoUser.TotalPoints : nextThreshold;
            ViewBag.TotalPoints = DemoUser.TotalPoints;
            return View();
        }
    }
}