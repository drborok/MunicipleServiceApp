using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesApp.Controllers
{
    public class EventsController : Controller
    {
        // A simple in-memory tracker of user preferences
        private static Dictionary<string, int> CategorySearchHistory = new();

        [HttpGet]
        public IActionResult Index(string? sortBy, string? category, string? searchDate)
        {
            var events = DataStore.EventQueue.ToList();

            // === 1. FILTERING ===
            if (!string.IsNullOrWhiteSpace(category))
            {
                events = events
                    .Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // Log the user's interest (frequency count)
                if (CategorySearchHistory.ContainsKey(category))
                    CategorySearchHistory[category]++;
                else
                    CategorySearchHistory[category] = 1;
            }

            if (!string.IsNullOrWhiteSpace(searchDate) && DateTime.TryParse(searchDate, out DateTime filterDate))
                events = events.Where(e => e.Date.Date == filterDate.Date).ToList();

            // === 2. SORTING ===
            events = sortBy switch
            {
                "name" => events.OrderBy(e => e.Title).ToList(),
                "category" => events.OrderBy(e => e.Category).ToList(),
                _ => events.OrderBy(e => e.Date).ToList()
            };

            // === 3. SMART RECOMMENDATION ENGINE ===
            List<Event> recommendations = new();

            if (CategorySearchHistory.Any())
            {
                // Find the user's most searched category
                var topCategory = CategorySearchHistory
                    .OrderByDescending(c => c.Value)
                    .First().Key;

                // Select up to 3 upcoming events from that category (not already filtered)
                recommendations = DataStore.EventQueue
                    .Where(e => e.Category.Equals(topCategory, StringComparison.OrdinalIgnoreCase))
                    .Take(3)
                    .ToList();

                ViewBag.RecommendationMessage = $"Based on your interest in '{topCategory}' events, you might also like:";
            }

            // === 4. PASS DATA TO VIEW ===
            ViewBag.SortBy = sortBy;
            ViewBag.Categories = DataStore.EventCategories;
            ViewBag.Recommendations = recommendations;

            return View(events);
        }

            [HttpGet]
            public IActionResult Details(int id)
            {
                var ev = DataStore.EventQueue.FirstOrDefault(e => e.Id == id);

                if (ev == null)
                    return NotFound(); // or return RedirectToAction("Index");

                return View(ev);
            }

        }
    }

