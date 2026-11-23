namespace Scooters.Models
{
    // View model за представяне на потребител в администраторския панел
    public class AdminUserViewModel
    {
        // Уникален идентификатор на потребителя (GUID)
        public Guid Id { get; set; }

        // Пълно име на потребителя — по подразбиране празен низ
        public string FullName { get; set; } = string.Empty;

        // Имейл адрес на потребителя — по подразбиране празен низ
        public string Email { get; set; } = string.Empty;

        // Флаг дали потребителят има администраторски права
        public bool IsAdmin { get; set; }

        // Брой направени поръчки от този потребител
        public int OrderCount { get; set; }
    }
}
