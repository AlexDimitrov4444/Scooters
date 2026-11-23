using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // Модел за потребител на приложението — представлява един ред в таблицата с потребители в базата данни
    public class User
    {
        // Уникален идентификатор на потребителя (GUID)
        public Guid Id { get; set; }

        // Пълно име на потребителя
        // Задължително поле; [MaxLength(100)] ограничава дължината до максимум 100 символа
        [MaxLength(100)]
        public required string FullName { get; set; }

        // Имейл адрес на потребителя — използва се за вход в системата
        // Задължително поле; [MaxLength(200)] ограничава дължината до максимум 200 символа
        [MaxLength(200)]
        public required string Email { get; set; }

        // Хеширана парола на потребителя (съхранява се хеш, а не чист текст, за сигурност)
        // Задължително поле — потребителят не може да бъде създаден без парола
        public required string PasswordHash { get; set; }

        // Флаг за администраторски достъп — по подразбиране false
        public bool IsAdmin { get; set; } = false;
    }
}
