using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Scooters.Models
{
    // Един артикул в поръчката
    public class OrderItem
    {
        // Уникален идентификатор на артикула (първичен ключ)
        // [Key] указва, че това е първичният ключ; стойността се инициализира с нов GUID
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Поръчка, към която принадлежи артикулът
        // Идентификатор на поръчката (външен ключ)
        public Guid OrderId { get; set; }
        // Навигационно свойство към свързаната поръчка (не може да бъде null)
        public Order Order { get; set; } = null!;

        // Продукт
        // Идентификатор на поръчания продукт
        public Guid ProductId { get; set; }

        // Име на продукта към момента на поръчката — задължително поле, максимум 100 символа
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        // Единична цена към момента на поръчката
        public decimal UnitPrice { get; set; }

        // Количество
        // Брой закупени единици от продукта
        public int Quantity { get; set; }

        // Изчислено поле — не се записва в базата данни
        // [NotMapped] указва, че свойството се изчислява на място (UnitPrice * Quantity) и не е колона
        [NotMapped]
        public decimal Subtotal => UnitPrice * Quantity;
    }
}
