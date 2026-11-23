using System.Text.Json;
using Scooters.Models;

namespace Scooters.Services
{
    // CartService управлява потребителската кошница.
    // Кошницата се пази в сесийната памет (ISession) като JSON низ, така че
    // да остава налична между отделните HTTP заявки на една и съща сесия.
    public class CartService
    {
        // Ключът, под който сериализираният списък с артикули се запазва в сесията
        private const string CartKey = "Cart";

        // Достъп до текущия HTTP контекст, от който взимаме сесията
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Зависимостта IHttpContextAccessor се подава чрез dependency injection
        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Помощно свойство — връща сесията на текущата заявка
        // (операторът ! показва, че HttpContext със сигурност не е null тук)
        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        // Прочита кошницата от сесията и я десериализира от JSON.
        // Ако няма запазена стойност (null) или десериализацията върне null,
        // връщаме нов празен списък, за да няма грешка при следващи операции.
        public List<CartItem> GetCart()
        {
            var json = Session.GetString(CartKey);
            return json == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        // Сериализира подадения списък с артикули в JSON и го записва в сесията
        private void SaveCart(List<CartItem> cart)
        {
            Session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        // Добавя артикул към кошницата.
        // Ако продуктът вече съществува — увеличава количеството му с подаденото;
        // ако не — добавя нов елемент. Накрая записва обновената кошница.
        public void AddToCart(CartItem item)
        {
            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.ProductId == item.ProductId);
            if (existing != null)
                existing.Quantity += item.Quantity;
            else
                cart.Add(item);
            SaveCart(cart);
        }

        // Задава точно количество на артикул по неговия ProductId.
        // Ако артикулът не е намерен — не прави нищо.
        // Задава конкретно количество; ако quantity <= 0 — маха артикула
        public void UpdateQuantity(Guid productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item == null) return;

            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;

            SaveCart(cart);
        }

        // Премахва от кошницата всички артикули с дадения ProductId
        public void RemoveFromCart(Guid productId)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == productId);
            SaveCart(cart);
        }

        // Изчиства кошницата, като записва празен списък в сесията
        public void ClearCart()
        {
            SaveCart(new List<CartItem>());
        }

        // Пресмята общата сума на кошницата (цена × количество за всеки артикул)
        public decimal GetTotal()
        {
            return GetCart().Sum(i => i.Price * i.Quantity);
        }
    }
}
