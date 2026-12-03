using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // View model за формата за вход (логване) на потребител
    public class LoginViewModel
    {
        // Имейл на потребителя
        // [DisplayName] задава етикет "Имейл"; [Required] — полето е задължително;
        // [EmailAddress] — стойността трябва да е валиден имейл адрес
        [DisplayName("Имейл или име")]
        [Required(ErrorMessage = "Имейлът или името е задължително")]
        // Премахнато EmailAddress validation - сега приема Email ИЛИ FullName
        public string Email { get; set; } = string.Empty;

        // Парола на потребителя
        // [DisplayName] задава етикет "Парола"; [Required] — полето е задължително;
        // [DataType(DataType.Password)] — полето се визуализира като поле за парола (скрити символи)
        [DisplayName("Парола")]
        [Required(ErrorMessage = "Паролата е задължителна")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Флаг "Запомни ме" — определя дали сесията на потребителя да остане активна
        // [DisplayName] задава етикет "Запомни ме"
        [DisplayName("Запомни ме")]
        public bool RememberMe { get; set; }
    }
}
