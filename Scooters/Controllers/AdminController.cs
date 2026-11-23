using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scooters.Data;
using Scooters.Models;

namespace Scooters.Controllers
{
    // AdminController — административен панел. Целият контролер е защитен с
    // политиката "AdminOnly" (достъп само за потребители с роля Admin).
    // Маршрут по подразбиране: /Admin/{action}
    [Authorize(Policy = "AdminOnly")]
    [Route("[controller]/[action]")]
    public class AdminController : Controller
    {
        // Достъп до базата данни (поръчки, продукти, потребители)
        private readonly AppDbContext _context;

        // Конструктор — DI инжектира контекста на базата
        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Акция Index (дашборд): изчислява агрегирани статистики за поръчките
        // и показва последните 5 поръчки. Маршрут: GET /Admin
        // GET /Admin — дашборд
        [HttpGet("/Admin")]
        public async Task<IActionResult> Index()
        {
            // Зареждаме всички поръчки, за да изчислим статистиките в паметта
            var orders = await _context.Orders.ToListAsync();
            // Общ брой поръчки
            ViewData["TotalOrders"] = orders.Count;
            // Общ оборот — сума на всички поръчки без отказаните
            ViewData["TotalRevenue"] = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total);
            // Брой поръчки по всеки статус
            ViewData["Pending"] = orders.Count(o => o.Status == OrderStatus.Pending);
            ViewData["Processing"] = orders.Count(o => o.Status == OrderStatus.Processing);
            ViewData["Shipped"] = orders.Count(o => o.Status == OrderStatus.Shipped);
            ViewData["Delivered"] = orders.Count(o => o.Status == OrderStatus.Delivered);
            ViewData["Cancelled"] = orders.Count(o => o.Status == OrderStatus.Cancelled);

            // Последните 5 поръчки (заедно с потребителя) за показване на дашборда
            var recent = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(recent);
        }

        // Акция Orders: връща страница (по 15) с всички поръчки и техните потребители.
        // GET /Admin/Orders — всички поръчки
        [HttpGet]
        public async Task<IActionResult> Orders(int page = 1)
        {
            // Размер на страницата — фиксиран на 15 записа
            const int pageSize = 15;
            // Базова заявка: поръчки с потребителите им, най-новите първи
            var query = _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt);

            // Общ брой записи (за изчисляване на броя страници)
            var total = await query.CountAsync();
            // Извличаме само записите за текущата страница (пагинация)
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Подаваме номера на текущата и общия брой страници към изгледа
            ViewData["Page"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling(total / (double)pageSize);
            return View(items);
        }

        // Акция OrderDetails: показва детайли за поръчка (с потребител и артикули).
        // GET /Admin/Orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> OrderDetails(Guid id)
        {
            // Зареждаме поръчката по ID заедно със свързаните потребител и артикули
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            // Ако няма такава поръчка — 404
            if (order == null) return NotFound();
            return View(order);
        }

        // Акция UpdateStatus: променя статуса на поръчка (POST, анти-CSRF защита).
        // При успех показва съобщение чрез TempData и се връща към детайлите.
        // POST /Admin/Orders/{id}/Status
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(Guid id, OrderStatus status)
        {
            // Намираме поръчката по ID
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            // Задаваме новия статус и записваме промяната
            order.Status = status;
            await _context.SaveChangesAsync();
            // Съобщение за успех, показвано веднъж след пренасочването
            TempData["Success"] = "Статусът е обновен.";
            return RedirectToAction(nameof(OrderDetails), new { id });
        }

        // Акция Products: показва всички продукти, подредени по име.
        // GET /Admin/Products
        [HttpGet]
        public async Task<IActionResult> Products()
        {
            // Зареждаме продуктите, сортирани по име
            var products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
            return View(products);
        }

        // Акция Users: списък с потребители и броя поръчки на всеки.
        // GET /Admin/Users
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            // Проекция директно в БД: данни за потребителя + брой негови поръчки
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id, u.FullName, u.Email, u.IsAdmin,
                    OrderCount = _context.Orders.Count(o => o.UserId == u.Id)
                })
                .ToListAsync();

            // Преобразуваме анонимния тип към AdminUserViewModel за изгледа
            return View(users.Select(u => new AdminUserViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                IsAdmin = u.IsAdmin,
                OrderCount = u.OrderCount
            }).ToList());
        }
    }
}
