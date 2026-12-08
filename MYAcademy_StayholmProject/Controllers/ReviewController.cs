using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_StayholmProject.Controllers
{
    public class ReviewController : Controller
    {
        public IActionResult ReviewList()
        {
            return View();
        }
    }
}
