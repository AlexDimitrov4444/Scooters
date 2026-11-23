using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // Модел на поръчка
    public class Order
    {
        // Уникален идентификатор на поръчката (първичен ключ)
        // [Key] указва, че това е първичният ключ; стойността се инициализира с нов GUID
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Потребител, направил поръчката
        // Идентификатор на потребителя (външен ключ)
        public Guid UserId { get; set; }
        // Навигационно свойство към свързания потребител (не може да бъде null)
        public User User { get; set; } = null!;

        // Дата и час на създаване на поръчката (UTC)
        // По подразбиране се задава текущото UTC време при създаване на обекта
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Текущ статус на поръчката
        // По подразбиране новосъздадената поръчка е в статус "Изчакваща" (Pending)
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        // Данни за доставка
        // Име на получателя — задължително поле, максимум 200 символа
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        // Телефон за връзка — задължително поле, максимум 30 символа
        [Required]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        // Адрес за доставка — задължително поле, максимум 300 символа
        [Required]
        [MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        // Град за доставка — задължително поле, максимум 100 символа
        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        // Обща сума на поръчката
        public decimal Total { get; set; }

        // Артикули в поръчката
        // Списък със свързаните артикули; инициализира се като празен списък
        public List<OrderItem> Items { get; set; } = new();
    }
}
