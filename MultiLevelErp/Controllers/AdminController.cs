using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MultiLevelErp.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {

       
        public IActionResult Index()
        {

            return View();

        }

        [Route("UserDashboard")]
        public IActionResult UserDashboard()
        {
            return View();
        }
    }
}