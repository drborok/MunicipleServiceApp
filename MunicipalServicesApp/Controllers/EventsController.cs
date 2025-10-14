using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using System;
using System.Linq;

namespace MunicipalServicesApp.Controllers
{
    public class EventsController : Controller
    {
        // Display all events + sorting/filtering/search
        [HttpGet]
        public IActionResult Index(string? sortBy, string? category, string? searchDate)
        {
            var events = DataStore.EventQueue.ToList();

            // Filter by category
            if (!string.IsNullOrWhiteSpace(category))
                events = events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            // Filter by date
            if (!string.IsNullOrWhiteSpace(searchDate) && DateTime.TryParse(searchDate, out DateTime filterDate))
                events = events.Where(e => e.Date.Date == filterDate.Date).ToList();

            // Sorting
            events = sortBy switch
            {
                "name" => events.OrderBy(e => e.Title).ToList(),
                "category" => events.OrderBy(e => e.Category).ToList(),
                _ => events.OrderBy(e => e.Date).ToList()
            };

            // Recommendation (shows top category user searched)
            if (!string.IsNullOrEmpty(category))
                ViewBag.Recommendation = $"You seem interested in '{category}' events. Check out other similar listings!";

            ViewBag.SortBy = sortBy;
            ViewBag.Categories = DataStore.EventCategories;
            return View(events);
        }
    }
}
