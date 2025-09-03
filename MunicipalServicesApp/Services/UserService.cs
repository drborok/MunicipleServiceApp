using MunicipalServicesApp.Models;

namespace MunicipalServicesApp.Services
{
    public class UserService
    {
        public User CurrentUser { get; set; } = new User { Name = "Citizen001" };
    }
}
