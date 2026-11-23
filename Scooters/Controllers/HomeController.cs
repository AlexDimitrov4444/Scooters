using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Scooters.Models;
using Scooters.Services;

namespace Scooters.Controllers
{
    // HomeController — начални и служебни страници на сайта.
    public class HomeController : Controller
    {
        // Услуга за достъп до продуктите, инжектирана чрез DI
        private readonly ProductService _productService;

        // Конструктор — DI инжектира услугата за продукти
        public HomeController(ProductService productService)
        {
            _productService = productService;
        }

        // GET /Home/Index — начална страница: показва всички продукти.
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        // GET /Home/Privacy — статична страница с политика за поверителност.
        public IActionResult Privacy()
        {
            return View();
        }

        // GET /Home/Error — обща страница за грешки. Кеширането е изключено,
        // за да не се запазва отговорът. Подава идентификатор на заявката за проследяване.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Акция StatusCode: по подадения HTTP код избира подходящ изглед —
        // 404 → NotFound, 403 → AccessDenied, всичко останало → Error.
        // Кеширането е изключено (NoStore).
        // Обработва HTTP грешки: 404, 403 и др.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCode(int code)
        {
            ViewData["StatusCode"] = code;
            return code switch
            {
                404 => View("NotFound"),
                403 => View("AccessDenied"),
                _   => View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier })
            };
        }
    }
}
