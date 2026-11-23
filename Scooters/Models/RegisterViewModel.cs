using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // View model за формата за регистрация на нов потребител
    public class RegisterViewModel
    {
        // Име на потребителя
        // [DisplayName] задава етикет "Име"; [Required] — задължително поле;
        // [StringLength] — дължина между 2 и 100 символа
        [DisplayName("Име")]
        [Required(ErrorMessage = "Името е задължително")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 100 символа")]
        public string FullName { get; set; } = string.Empty;

        // Имейл на потребителя
        // [DisplayName] задава етикет "Имейл"; [Required] — задължително поле;
        // [EmailAddress] — стойността трябва да е валиден имейл адрес
        [DisplayName("Имейл")]
        [Required(ErrorMessage = "Имейлът е задължителен")]
        [EmailAddress(ErrorMessage = "Въведете валиден имейл")]
        public string Email { get; set; } = string.Empty;

        // Парола на потребителя
        // [DisplayName] задава етикет "Парола"; [Required] — задължително поле;
        // [StringLength] — минимум 6 символа; [DataType(DataType.Password)] — поле за парола (скрити символи)
        [DisplayName("Парола")]
        [Required(ErrorMessage = "Паролата е задължителна")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да е поне 6 символа")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Потвърждение на паролата
        // [DisplayName] задава етикет "Потвърди парола"; [Required] — задължително поле;
        // [DataType(DataType.Password)] — поле за парола (скрити символи);
        // [Compare] — стойността трябва да съвпада със стойността на полето Password
        [DisplayName("Потвърди парола")]
        [Required(ErrorMessage = "Потвърждението е задължително")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
