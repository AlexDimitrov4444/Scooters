using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scooters.Models;
using Scooters.Services;

namespace Scooters.Controllers
{
    // ProductController управлява всички действия свързани с продуктите (тротинетките)
    // Маршрутът е: /Product/{action}/{id?}
    [Route("[controller]/[action]")]
    public class ProductController : Controller
    {
        // Бизнес логиката за продукти — инжектира се автоматично
        private readonly ProductService _productService;
        // Услуга за запазване на качените изображения на продуктите
        private readonly ImageUploadService _imageUploadService;

        // Конструктор — DI инжектира услугите за продукти и изображения
        public ProductController(ProductService productService, ImageUploadService imageUploadService)
        {
            _productService = productService;
            _imageUploadService = imageUploadService;
        }

        // GET /Product/Index — списък с продукти с търсене (q) и сортиране (sort).
        public async Task<IActionResult> Index(string? q, string? sort)
        {
            // Подаваме текущите параметри на търсене/сортиране към изгледа
            ViewData["Search"] = q ?? string.Empty;
            ViewData["Sort"] = sort ?? "name";
            // Зареждаме продуктите според подадените филтър и подредба
            var products = await _productService.GetAllProductsAsync(q, sort);
            return View(products);
        }

        // Акция Details: зарежда един продукт по ID и го показва.
        // GET /Product/Details/{id} — показва детайлна информация за един продукт
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            // Ако продуктът не съществува, връщаме 404
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // Акция Create (GET): връща празна форма за нов продукт. Само за администратори.
        // GET /Product/Create — показва формата за добавяне на нов продукт
        // [Authorize(Policy = "AdminOnly")] — само влезли потребители имат достъп
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Акция Create (POST): валидира модела, прикача качената снимка и записва новия продукт.
        // При успех показва съобщение (TempData) и пренасочва към списъка.
        // POST /Product/Create — обработва изпратената форма за нов продукт
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken] // Защита срещу CSRF атаки
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            // Проверяваме дали данните от формата са валидни (според атрибутите в модела)
            // Опитваме се да запазим качената снимка; при грешка връщаме формата
            if (!await TryAssignImageAsync(product, imageFile))
            {
                return View(product);
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            // Записваме продукта в базата и уведомяваме за успех
            await _productService.AddProductAsync(product);
            TempData["Success"] = "Моделът е добавен успешно.";
            return RedirectToAction(nameof(Index));
        }

        // Акция Edit (GET): зарежда продукта по ID и го подава към формата за редакция.
        // GET /Product/Edit/{id} — показва формата за редактиране на продукт
        [Authorize(Policy = "AdminOnly")]
        [HttpGet("{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            // Подаваме съществуващите данни към формата
            return View(product);
        }

        // Акция Edit (POST): записва промените по съществуващ продукт.
        // POST /Product/Edit/{id} — записва промените по продукта
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Product product, IFormFile? imageFile)
        {
            // Проверка: ID от URL трябва да съвпада с ID от формата
            if (id != product.Id)
            {
                return BadRequest();
            }

            // Прикачаме евентуално нова снимка
            if (!await TryAssignImageAsync(product, imageFile))
            {
                return View(product);
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            try
            {
                await _productService.UpdateProductAsync(product);
            }
            catch (KeyNotFoundException)
            {
                // Продуктът не е намерен при обновяване
                return NotFound();
            }

            TempData["Success"] = "Промените са запазени.";
            return RedirectToAction(nameof(Index));
        }

        // Акция UploadImage: качва само снимката на съществуващ продукт.
        // POST /Product/UploadImage/{id} — качва само снимката на продукт (от Home страницата)
        // Използва се от бутона "📷 Смени снимка" върху картите
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(Guid id, IFormFile? imageFile)
        {
            // Намираме продукта; ако липсва — 404
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Опитваме се да запазим снимката; при грешка връщаме към началото със съобщение
            if (!await TryAssignImageAsync(product, imageFile))
            {
                TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage
                    ?? "Снимката не беше качена.";
                return RedirectToAction("Index", "Home");
            }

            // Ако наистина е качен файл, записваме промяната по продукта
            if (imageFile != null && imageFile.Length > 0)
            {
                await _productService.UpdateProductAsync(product);
                TempData["Success"] = "Снимката е обновена.";
            }

            return RedirectToAction("Index", "Home");
        }

        // Акция Delete: изтрива продукт по ID; TempData известява при успех.
        // POST /Product/Delete — изтрива продукт по ID
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            TempData["Success"] = "Моделът е изтрит.";
            return RedirectToAction(nameof(Index));
        }

        // Помощен метод: запазва качената снимка чрез ImageUploadService.
        // При грешка добавя съобщение към ModelState и връща false;
        // при успех задава product.ImageUrl (ако има нов файл) и връща true.
        private async Task<bool> TryAssignImageAsync(Product product, IFormFile? imageFile)
        {
            // Опитваме се да запазим файла; услугата връща URL и/или съобщение за грешка
            var (url, error) = await _imageUploadService.SaveAsync(imageFile);
            if (error != null)
            {
                ModelState.AddModelError("imageFile", error);
                return false;
            }

            // Ако има нов валиден URL, го залагаме на продукта
            if (url != null)
            {
                product.ImageUrl = url;
            }

            return true;
        }
    }
}

