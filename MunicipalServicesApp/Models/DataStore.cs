using System;
using System.Collections.Generic;

namespace MunicipalServicesApp.Models
{
    public static class DataStore
    {
        public static Dictionary<int, Event> EventDictionary = new();
        public static Queue<Event> EventQueue = new();
        public static HashSet<string> EventCategories = new();

        static DataStore()
        {
            SeedEvents();
        }

        private static void SeedEvents()
        {
            var sampleEvents = new List<Event>
            {
                new Event { Id = 1, Title = "Water Maintenance", Category = "Utilities", Description = "Scheduled water maintenance in Zone 3", Date = DateTime.Now.AddDays(1)},
                new Event { Id = 2, Title = "Community Clean-Up", Category = "Environment", Description = "Join us for the local park clean-up", Date = DateTime.Now.AddDays(3)},
                new Event { Id = 3, Title = "Town Hall Meeting", Category = "Governance", Description = "Monthly meeting at the community center", Date = DateTime.Now.AddDays(5)},
                new Event { Id = 4, Title = "Power Outage Notice", Category = "Utilities", Description = "Expected power outage for 2 hours in Block A", Date = DateTime.Now.AddDays(2)},
                new Event { Id = 5, Title = "Youth Sports Day", Category = "Community", Description = "Sports activities at the main field", Date = DateTime.Now.AddDays(10)},
                new Event { Id = 6, Title = "Recycling Drive", Category = "Environment", Description = "Collect recyclables at the town depot", Date = DateTime.Now.AddDays(4)},
                new Event { Id = 7, Title = "Fire Safety Workshop", Category = "Safety", Description = "Learn essential fire prevention techniques", Date = DateTime.Now.AddDays(7)},
                new Event { Id = 8, Title = "Traffic Update", Category = "Transport", Description = "Temporary road closure due to repairs", Date = DateTime.Now.AddDays(6)},
                new Event { Id = 9, Title = "Community Garden Launch", Category = "Environment", Description = "Opening of new eco-garden", Date = DateTime.Now.AddDays(8)},
                new Event { Id = 10, Title = "Flood Warning", Category = "Safety", Description = "Possible flooding in low-lying areas", Date = DateTime.Now.AddDays(9)},
                new Event { Id = 11, Title = "Elderly Support Fair", Category = "Community", Description = "Health and social support for senior citizens", Date = DateTime.Now.AddDays(11)},
                new Event { Id = 12, Title = "Local Market Day", Category = "Community", Description = "Farmers market at the square", Date = DateTime.Now.AddDays(12)},
                new Event { Id = 13, Title = "Waste Collection Delay", Category = "Utilities", Description = "Collection delayed by one day", Date = DateTime.Now.AddDays(13)},
                new Event { Id = 14, Title = "Public Library Reopening", Category = "Education", Description = "Renovated library opens to public", Date = DateTime.Now.AddDays(14)},
                new Event { Id = 15, Title = "Police Awareness Day", Category = "Safety", Description = "Meet your local officers and learn about safety programs", Date = DateTime.Now.AddDays(15)}
            };

            foreach (var ev in sampleEvents)
            {
                EventDictionary[ev.Id] = ev;
                EventQueue.Enqueue(ev);
                EventCategories.Add(ev.Category);
            }
        }
    }
}
