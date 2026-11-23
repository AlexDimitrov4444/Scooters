using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scooters.Data;
using Scooters.Models;
using Scooters.Services;

namespace Scooters.Controllers
{
    // CartController управлява количката за пазаруване и завършването на поръчка
    // (checkout). Количката се поддържа от CartService, а продуктите — от ProductService.
    // Маршрут: /Cart/{action}
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        // Услуга за работа с количката (добавяне, премахване, изчистване, обща сума)
        private readonly CartService _cartService;
        // Услуга за достъп до продуктите
        private readonly ProductService _productService;
        // Достъп до базата данни (за запис на поръчки)
        private readonly AppDbContext _context;

        // Конструктор — DI инжектира услугите и контекста на базата
        public CartController(CartService cartService, ProductService productService, AppDbContext context)
        {
            _cartService = cartService;
            _productService = productService;
            _context = context;
        }

        // GET /Cart/Index — показва съдържанието на количката и общата сума.
        [HttpGet]
        public IActionResult Index()
        {
            // Вземаме артикулите и общата сума от услугата на количката
            var cart = _cartService.GetCart();
            ViewData["Total"] = _cartService.GetTotal();
            return View(cart);
        }

        // POST /Cart/AddToCart — добавя продукт (по ID) в количката с количество 1.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(Guid productId)
        {
            // Зареждаме продукта; ако не съществува — 404
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null) return NotFound();

            // Създаваме артикул за количката на база данните на продукта
            var item = new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = 1
            };
            _cartService.AddToCart(item);
            // Връщаме потребителя към страницата с количката
            return RedirectToAction("Index", "Cart");
        }

        // POST /Cart/RemoveFromCart — премахва артикул от количката по ID на продукт.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(Guid productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToAction(nameof(Index));
        }

        // POST /Cart/ClearCart — изчиства цялата количка.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            _cartService.ClearCart();
            return RedirectToAction(nameof(Index));
        }

        // Акция Checkout (GET): показва формата за доставка. Само за влезли потребители.
        // Ако количката е празна, връща към страницата на количката.
        // GET /Cart/Checkout — форма за доставка
        [HttpGet]
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            // Празна количка — няма какво да поръчваме
            if (!cart.Any())
                return RedirectToAction(nameof(Index));

            // Предварително попълваме името от claims на влезлия потребител
            var userName = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
            var vm = new CheckoutViewModel
            {
                FullName = userName,
                Items = cart,
                Total = _cartService.GetTotal()
            };
            return View(vm);
        }

        // Акция Checkout (POST): валидира формата и създава нова поръчка в базата,
        // след което изчиства количката и пренасочва към потвърждението.
        // POST /Cart/Checkout — запис на поръчката
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel vm)
        {
            var cart = _cartService.GetCart();
            // Празна количка — връщаме към количката
            if (!cart.Any())
                return RedirectToAction(nameof(Index));

            // Довършваме модела с артикулите и сумата от количката
            vm.Items = cart;
            vm.Total = _cartService.GetTotal();

            // Ако данните за доставка са невалидни — показваме формата отново
            if (!ModelState.IsValid)
                return View(vm);

            // Взимаме ID на потребителя от claims
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            // Създаваме новата поръчка със статус "Pending" и артикулите от количката
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                FullName = vm.FullName,
                Phone = vm.Phone,
                Address = vm.Address,
                City = vm.City,
                Total = vm.Total,
                Items = cart.Select(c => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = c.ProductId,
                    ProductName = c.Name,
                    UnitPrice = c.Price,
                    Quantity = c.Quantity
                }).ToList()
            };

            // Записваме поръчката и изчистваме количката
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            _cartService.ClearCart();

            // Пренасочваме към страницата за потвърждение на поръчката
            return RedirectToAction(nameof(OrderConfirmation), new { id = order.Id });
        }

        // Акция OrderConfirmation: показва потвърждение за поръчка по ID.
        // Достъпна е само за собственика на поръчката или за администратор.
        // GET /Cart/OrderConfirmation/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> OrderConfirmation(Guid id)
        {
            // ID на текущия потребител
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(userIdStr, out var userId);

            // Зареждаме поръчката с артикулите; достъп има собственикът или админ
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && (o.UserId == userId || User.IsInRole("Admin")));

            if (order == null) return NotFound();
            return View(order);
        }
    }
}
