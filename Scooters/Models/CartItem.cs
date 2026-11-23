namespace Scooters.Models
{
    // Модел за един артикул в пазарската кошница
    public class CartItem
    {
        // Идентификатор (GUID) на продукта, който е добавен в кошницата
        public Guid ProductId { get; set; }

        // Име (модел) на продукта — по подразбиране празен низ
        public string Name { get; set; } = string.Empty;

        // Единична цена на продукта (в лева)
        public decimal Price { get; set; }

        // Брой (количество) от съответния продукт в кошницата
        public int Quantity { get; set; }
    }
}
