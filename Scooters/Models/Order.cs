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
        // [RegularExpression] позволява само букви (кирилица и латиница), интервали и тирета
        [Required]
        [MaxLength(200)]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Името може да съдържа само букви, интервали и тирета.")]
        public string FullName { get; set; } = string.Empty;

        // Телефон за връзка — задължително поле, цяло число (long)
        // [Range] ограничава стойността между 7-цифрен и 15-цифрен номер
        [Required]
        [Range(1000000L, 999999999999999L, ErrorMessage = "Телефонът трябва да е цяло число между 7 и 15 цифри.")]
        public long Phone { get; set; }

        // Адрес за доставка — задължително поле, максимум 300 символа
        // [RegularExpression] позволява букви, цифри, интервали, запетая, точка, тире и №
        [Required]
        [MaxLength(300)]
        [RegularExpression(@"^[А-Яа-яA-Za-z0-9\s\.,\-№]+$", ErrorMessage = "Адресът може да съдържа само букви, цифри, интервали, запетая, точка, тире и №.")]
        public string Address { get; set; } = string.Empty;

        // Град за доставка — задължително поле, максимум 100 символа
        // [RegularExpression] позволява само букви (кирилица и латиница), интервали и тирета
        [Required]
        [MaxLength(100)]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Градът може да съдържа само букви, интервали и тирета.")]
        public string City { get; set; } = string.Empty;

        // Обща сума на поръчката
        public decimal Total { get; set; }

        // Артикули в поръчката
        // Списък със свързаните артикули; инициализира се като празен списък
        public List<OrderItem> Items { get; set; } = new();
    }
}
