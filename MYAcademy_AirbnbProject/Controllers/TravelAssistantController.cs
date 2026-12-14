using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class TravelAssistantController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
