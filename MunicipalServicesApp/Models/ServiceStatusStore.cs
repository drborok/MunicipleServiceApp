using System;
using System.Collections.Generic;
using MunicipalServicesApp.DataStructures;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Models
{
    public static class ServiceStatusStore
    {
        // BST for lookups by RequestId ("W-001")
        public static BinarySearchTree<ServiceRequest> RequestTree = new BinarySearchTree<ServiceRequest>();

        // Priority heap: lower 'Severity' means higher priority
        public static BinaryMinHeap<ServiceRequest> PriorityHeap = new BinaryMinHeap<ServiceRequest>();

        // Processing queue (linked-list style)
        public static LinkedList<ServiceRequest> ProcessingQueue = new LinkedList<ServiceRequest>();

        // Resolved list
        public static List<ServiceRequest> ResolvedRequests = new List<ServiceRequest>();

        // Department graph
        public static DepartmentGraph DeptGraph = new DepartmentGraph();

        // simple incremental counters per department
        private static Dictionary<string, int> counters = new Dictionary<string, int>();

        static ServiceStatusStore()
        {
            // Setup departments and connections
            DeptGraph.AddDepartment("W"); // Water
            DeptGraph.AddDepartment("S"); // Sanitation
            DeptGraph.AddDepartment("R"); // Roads
            DeptGraph.AddDepartment("E"); // Electricity

            // Example cross-department connections (hand-offs)
            DeptGraph.Connect("W", "S"); // water issues can link to sanitation
            DeptGraph.Connect("R", "E"); // road works may need electricity coordination
            DeptGraph.Connect("S", "R");

            // seed some requests
            SeedRequests();
        }

        private static void SeedRequests()
        {
            AddNewRequest("W", "Minor leak", "Small leak in residential block.", 2);
            AddNewRequest("R", "Pothole", "Large pothole near Main St.", 5);
            AddNewRequest("S", "Overflow bin", "Garbage bin overflowing.", 7);
            AddNewRequest("E", "Street light outage", "Several lights off on 2nd Ave.", 4);
            AddNewRequest("W", "Burst pipe", "Major burst, immediate attention.", 1);
        }

        public static ServiceRequest AddNewRequest(string deptPrefix, string title, string desc, int severity = 5)
        {
            if (!counters.ContainsKey(deptPrefix)) counters[deptPrefix] = 0;
            counters[deptPrefix]++;
            var req = new ServiceRequest(deptPrefix, counters[deptPrefix], title, desc, severity);
            // Insert into BST for record
            RequestTree.Insert(req.RequestId, req);
            // Put into priority heap for triage
            PriorityHeap.Push(req.Severity, req);
            // Mark queued
            req.Status = RequestStatus.Queued;
            return req;
        }

        // Move next from heap to processing queue
        public static ServiceRequest? DequeueNextForProcessing()
        {
            if (PriorityHeap.IsEmpty()) return null;
            var next = PriorityHeap.Pop();
            next.Status = RequestStatus.InProgress;
            ProcessingQueue.AddLast(next);
            return next;
        }

        // Mark first processing request as resolved
        public static bool ResolveNextProcessing()
        {
            if (ProcessingQueue.First == null) return false;
            var req = ProcessingQueue.First.Value;
            ProcessingQueue.RemoveFirst();
            req.Status = RequestStatus.Resolved;
            ResolvedRequests.Add(req);
            // also update BST stored object
            RequestTree.Insert(req.RequestId, req);
            return true;
        }

        public static IEnumerable<ServiceRequest> AllRequests() => RequestTree.InOrderValues();
    }
}
