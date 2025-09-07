namespace MunicipalServicesApp.Models
{
    public class Issue
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ReporterName { get; set; } = "";
        public string Location { get; set; } = "";
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public bool Resolved { get; set; } = false;
        public int PointsAwarded { get; set; } = 0;

        
        public string? MediaPath { get; set; }
    }
}
