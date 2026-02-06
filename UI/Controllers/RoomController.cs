using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [AllowAnonymous]
    public class RoomController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}