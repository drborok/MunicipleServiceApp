using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly GamificationService _game;
        private readonly UserService _userService;

        public HomeController(GamificationService game, UserService userService)
        {
            _game = game;
            _userService = userService;
        }

        public IActionResult Index()
        {
            var user = _userService.CurrentUser;
            ViewBag.User = user;
            ViewBag.Badges = _game.GetAllBadges();

            int nextThreshold = int.MaxValue;
            foreach (var b in _game.GetAllBadges())
                if (b.ThresholdPoints > user.TotalPoints && b.ThresholdPoints < nextThreshold)
                    nextThreshold = b.ThresholdPoints;

            ViewBag.NextThreshold = nextThreshold == int.MaxValue ? user.TotalPoints : nextThreshold;
            ViewBag.TotalPoints = user.TotalPoints;

            return View();
        }
    }
}
