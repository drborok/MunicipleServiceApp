namespace MunicipalServicesApp.Models
{
    public class User
    {
        public string Name { get; set; } = "Guest";
        public int TotalPoints { get; set; } = 0;
        public List<string> Badges { get; set; } = new();
    }
}
