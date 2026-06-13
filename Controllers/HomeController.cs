using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UsingDependencies.Interfaces;
using UsingDependencies.Models;

namespace UsingDependencies.Controllers
{
    public class HomeController : Controller
    {
        private readonly INameProviderService _nameProviderService;

        public HomeController(INameProviderService nameProviderService)
        {
            _nameProviderService = nameProviderService;
        }

        public IActionResult Index()
        {
            var data = _nameProviderService.GetNames();
            return View(data);
        }
    }
}
