using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly GamificationService _game;
        private static User DemoUser = new User { Name =}