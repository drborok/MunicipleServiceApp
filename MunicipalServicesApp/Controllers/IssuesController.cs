using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Controllers
{
    public class IssuesController : Controller
    {
        private readonly IssueLinkedList _repo;
        private readonly GamificationService _game;
        private readonly UserService _userService;

        public IssuesController(IssueLinkedList repo, GamificationService game, UserService userService)
        {
            _repo = repo;
            _game = game;
            _userService = userService;
        }

        public IActionResult Index()
        {
            var issues = _repo.ToEnumerable();
            ViewBag.User = _userService.CurrentUser;
            return View(issues);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Issue model, IFormFile? mediaFile)
        {
            if (string.IsNullOrWhiteSpace(model.Location) || string.IsNullOrWhiteSpace(model.Description) || string.IsNullOrWhiteSpace(model.Category))
            {
                TempData["Error"] = "All fields are required.";
                return View(model);
            }

            // Save file if uploaded
            if (mediaFile != null && mediaFile.Length > 0)
            {
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsPath))
                    Directory.CreateDirectory(uploadsPath);

                
                var reporterName = string.IsNullOrWhiteSpace(model.ReporterName) ? "Anonymous" : model.ReporterName;
                reporterName = string.Concat(reporterName.Split(Path.GetInvalidFileNameChars()))
                                     .Replace(" ", "_");

                
                var fileName = $"{reporterName}_{Guid.NewGuid()}_{Path.GetFileName(mediaFile.FileName)}";

                var filePath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    mediaFile.CopyTo(stream);
                }

                model.MediaPath = "/uploads/" + fileName;
            }

            // Gamification
            int points = _game.AwardPointsForIssue(model);
            var user = _userService.CurrentUser;
            user.TotalPoints += points;
            var newBadges = _game.CheckForNewBadges(user);

            _repo.Add(model);

            TempData["Success"] = $"Issue submitted. You earned {points} points.";
            if (newBadges.Any()) TempData["Badges"] = string.Join(", ", newBadges.Select(b => b.Title));

            return RedirectToAction("Index");
        }
    }
}