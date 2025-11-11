using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using System.Linq;

namespace MunicipalServicesApp.Controllers
{
    public class ServiceStatusController : Controller
    {
        public IActionResult Index()
        {
            var all = ServiceStatusStore.AllRequests().ToList();
            ViewBag.Processing = ServiceStatusStore.ProcessingQueue.ToList();
            ViewBag.Resolved = ServiceStatusStore.ResolvedRequests;
            ViewBag.PendingHeapCount = GetHeapCount();
            ViewBag.Graph = ServiceStatusStore.DeptGraph;
            return View(all);
        }

        private int GetHeapCount()
        {
            // private reflection of heap count (we have Count property)
            return ServiceStatusStore.PriorityHeap.Count;
        }

        [HttpPost]
        public IActionResult Add(string dept, string title, string description, int severity = 5)
        {
            if (string.IsNullOrWhiteSpace(dept) || string.IsNullOrWhiteSpace(title))
            {
                TempData["Error"] = "Department and title required.";
                return RedirectToAction("Index");
            }
            var req = ServiceStatusStore.AddNewRequest(dept.ToUpperInvariant(), title, description, severity);
            TempData["Success"] = $"Request {req.RequestId} added and queued (severity {severity}).";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ProcessNext()
        {
            var next = ServiceStatusStore.DequeueNextForProcessing();
            if (next == null) TempData["Error"] = "No pending requests.";
            else TempData["Success"] = $"Request {next.RequestId} moved to In Progress.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ResolveNext()
        {
            var ok = ServiceStatusStore.ResolveNextProcessing();
            if (!ok) TempData["Error"] = "No requests in processing queue.";
            else TempData["Success"] = "Next processing request marked as Resolved.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            var req = ServiceStatusStore.RequestTree.Search(id);
            if (req == null) return NotFound();
            return View(req);
        }
    }
}
