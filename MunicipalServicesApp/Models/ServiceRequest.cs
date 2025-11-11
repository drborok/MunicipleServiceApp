namespace MunicipalServicesApp.Models
{
    public enum RequestStatus
    {
        Submitted,
        Queued,
        InProgress,
        Resolved
    }

    public class ServiceRequest
    {
        // e.g. "W-001"
        public string RequestId { get; set; } = "";
        public string DepartmentPrefix { get; set; } = ""; // W,S,R,E ...
        public int NumericId { get; set; } // 1,2,3...
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Severity { get; set; } = 5; // 1=highest priority, 10=lowest
        public RequestStatus Status { get; set; } = RequestStatus.Submitted;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ServiceRequest() { }

        public ServiceRequest(string prefix, int num, string title, string desc, int severity = 5)
        {
            DepartmentPrefix = prefix;
            NumericId = num;
            RequestId = $"{prefix}-{num:D3}";
            Title = title;
            Description = desc;
            Severity = severity;
            CreatedAt = DateTime.UtcNow;
            Status = RequestStatus.Submitted;
        }
        public int ProgressPercent
        {
            get
            {
                return Status switch
                {
                    RequestStatus.Submitted => 25,
                    RequestStatus.Queued => 50,
                    RequestStatus.InProgress => 75,
                    RequestStatus.Resolved => 100,
                    _ => 0
                };
            }
        }
    }
}