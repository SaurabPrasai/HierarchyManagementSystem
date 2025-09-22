using System.Diagnostics;
using MultiLevelErp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MultiLevelErp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var JSONData = new
            {
                Name = "John Doe",
                Age = 30,
                Occupation = "Software Developer"
            };
            return Json(JSONData);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
