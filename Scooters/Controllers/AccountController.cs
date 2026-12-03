using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scooters.Data;
using Scooters.Models;

namespace Scooters.Controllers
{
    // AccountController управлява автентикацията и потребителския акаунт: вход (Login),
    // регистрация (Register), изход (Logout) и преглед на собствените поръчки.
    // Използва cookie-базирана автентикация и хеширане на паролите чрез IPasswordHasher.
    public class AccountController : Controller
    {
        // Достъп до базата данни (потребители и поръчки)
        private readonly AppDbContext _context;
        // Услуга за хеширане и проверка на пароли (ASP.NET Core Identity)
        private readonly IPasswordHasher<User> _passwordHasher;

        // Конструктор — DI инжектира контекста на базата и хешъра за пароли
        public AccountController(AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Акция Orders: връща поръчките на текущо влезлия потребител, подредени
        // по дата на създаване в низходящ ред. Само за автентикирани потребители.
        // GET /Account/Orders — моите поръчки
        [Authorize]
        public async Task<IActionResult> Orders()
        {
            // Идентификаторът на потребителя се пази в claim-а NameIdentifier
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Преобразуваме текста към Guid (при неуспех userId остава Guid.Empty)
            Guid.TryParse(userIdStr, out var userId);

            // Заявка към БД: само поръчките на този потребител, най-новите първи
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        // Акция OrderDetails: показва подробности за конкретна поръчка, но само
        // ако тя принадлежи на текущия потребител. Ако не е намерена — връща 404.
        // GET /Account/OrderDetails/{id} — детайли на поръчка
        [Authorize]
        public async Task<IActionResult> OrderDetails(Guid id)
        {
            // Идентификатор на текущия потребител от claims
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(userIdStr, out var userId);

            // Зареждаме поръчката с артикулите ѝ; филтърът гарантира, че
            // потребителят вижда само собствената си поръчка
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            // Ако поръчката липсва или не е на този потребител — 404
            if (order == null) return NotFound();
            return View(order);
        }

        // POST /Account/DeleteOrder/{id} — изтрива поръчка само ако е в статус Pending
        // и принадлежи на текущия потребител.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid.TryParse(userIdStr, out var userId);

            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Pending)
            {
                TempData["Error"] = "Може да изтриете само поръчки в статус „Изчакваща“.";
                return RedirectToAction(nameof(Orders));
            }

            _context.OrderItems.RemoveRange(order.Items);
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Поръчка #{order.Id.ToString().Substring(0, 8).ToUpper()} беше изтрита успешно.";
            return RedirectToAction(nameof(Orders));
        }

        // GET /Account/Login — показва формата за вход (достъпна анонимно).
        // returnUrl се запазва, за да върне потребителя към исканата страница след вход.
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // GET /Account/SignIn — съвместимост със старото име: пренасочва към Login.
        [HttpGet]
        [AllowAnonymous]
        public IActionResult SignIn(string? returnUrl = null)
        {
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        // POST /Account/Login — обработва изпратената форма за вход.
        // Защитен с анти-CSRF токен; при невалидни данни връща формата с грешки.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            // Ако моделът не премине валидация, показваме формата отново
            if (!ModelState.IsValid)
                return View(model);

            // Нормализираме входа (без интервали, с малки букви)
            var normalizedInput = model.Email.Trim().ToLowerInvariant();
            
            // Търсим потребител по Email (точно съвпадение) ИЛИ по FullName (case-insensitive)
            // Зареждаме потребителите и правим case-insensitive сравнение в паметта,
            // защото SQLite не поддържа ToLower() в LINQ queries за кирилица
            var user = await _context.Users
                .Where(u => u.Email == normalizedInput)
                .FirstOrDefaultAsync();
            
            // Ако не е намерен по email, търсим по FullName
            if (user == null)
            {
                var allUsers = await _context.Users.ToListAsync();
                user = allUsers.FirstOrDefault(u => 
                    u.FullName.Trim().Equals(model.Email.Trim(), StringComparison.OrdinalIgnoreCase));
            }
            
            // Потребител с такъв имейл/име не съществува
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Невалиден имейл/име или парола.");
                return View(model);
            }

            // Проверяваме въведената парола спрямо записания хеш
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Невалиден имейл/име или парола.");
                return View(model);
            }

            // Успешен вход — създаваме cookie сесия за потребителя
            await SignInUser(user, model.RememberMe);
            // Ако има валиден локален returnUrl, връщаме потребителя там
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Иначе отиваме на началната страница
            return RedirectToAction("Index", "Home");
        }

        // GET /Account/Register — показва формата за регистрация на нов потребител.
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // POST /Account/Register — създава нов потребител с хеширана парола и го вписва.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Валидация на подадените данни
            if (!ModelState.IsValid)
                return View(model);

            // Нормализираме имейла и проверяваме дали вече не е зает
            var normalizedEmail = model.Email.Trim().ToLowerInvariant();
            if (await _context.Users.AnyAsync(u => u.Email == normalizedEmail))
            {
                ModelState.AddModelError(nameof(model.Email), "Този имейл вече е регистриран.");
                return View(model);
            }

            // Създаваме нов потребител с нов Guid и временно празен хеш
            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = model.FullName,
                Email = normalizedEmail,
                PasswordHash = string.Empty
            };
            // Хешираме паролата и записваме потребителя в базата
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Вписваме потребителя веднага (без "запомни ме") и отиваме на началото
            await SignInUser(user, rememberMe: false);
            return RedirectToAction("Index", "Home");
        }

        // POST /Account/Logout — изтрива auth cookie-то и пренасочва към началната страница.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // Помощен метод: изгражда claims за потребителя и създава cookie сесия.
        // rememberMe определя дали сесията да е постоянна (IsPersistent).
        private async Task SignInUser(User user, bool rememberMe)
        {
            // Базови claims: ID, име и имейл на потребителя
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email)
            };

            // Администраторите получават допълнителна роля "Admin"
            if (user.IsAdmin)
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));

            // Създаваме identity/principal и вписваме потребителя по cookie схемата
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = rememberMe });
        }
    }
}
