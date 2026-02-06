using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    [AllowAnonymous]
    public class ErrorPage : Controller
    {
        public IActionResult Error1()
        {
            return View();
        }
    }
}
