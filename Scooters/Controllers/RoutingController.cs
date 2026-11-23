using Microsoft.AspNetCore.Mvc;

namespace Scooters.Controllers
{
    // RoutingController — служебен контролер за показване на страницата,
    // свързана с маршрутизирането (информационна/основна страница).
    public class RoutingController : Controller
    {
        // GET /Routing/Default — връща основния изглед на този контролер.
        public IActionResult Default()
        {
            return View();
        }
    }
}
