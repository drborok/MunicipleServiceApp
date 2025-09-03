using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Controllers
{
    public class IssuesController : Controller
    {
        private readonly IssueLinkedList _repo;
        private readonly GamificationService _game;
        private static User DemoUser = new User { Name = "Citizen001" };

        public IssuesController(IssueLinkedList repo, GamificationService game)
        {
            _repo = repo;
            _game = game;
        }

        public IActionResult Index()
        {
            var issues = _repo.ToEnumerable();
            ViewBag.User = DemoUser;
            return View(issues);
        }
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Issue model)
        {
            if (string.IsNullOrWhiteSpace(model.Location) || string.IsNullOrWhiteSpace(model.Description) || string.IsNullOrWhiteSpace(model.Category))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View(model);
            }
            int points = _game.AwardPointsForIssue(model);
            DemoUser.TotalPoints += points;
            var newBadges = _game.CheckForNewBadges(DemoUser);

            _repo.Add(model);

            TempData["Success"] = $"Issue submitted. You earned {points} points.";
            if (newBadges.Any()) TempData["Badges"] = string.Join(", ", newBadges.Select(b => b.Title));
            return RedirectToAction("Index");

        }
    }
}
