using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // View model за страницата за плащане / завършване на поръчка
    // Съдържа данните за доставка, въведени от потребителя, и обобщение на кошницата
    public class CheckoutViewModel
    {
        // Име на получателя — задължително поле
        // [Display] задава етикет "Три имена" за показване във формата
        // [RegularExpression] позволява само букви (кирилица и латиница), интервали и тирета;
        // [StringLength] ограничава дължината между 3 и 100 символа
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Името трябва да е между 3 и 100 символа.")]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Името може да съдържа само букви, интервали и тирета.")]
        [Display(Name = "Три имена")]
        public string FullName { get; set; } = string.Empty;

        // Телефон за връзка — задължително поле, цяло число (long)
        // [Range] ограничава стойността между 7-цифрен и 15-цифрен номер
        [Required(ErrorMessage = "Полето е задължително.")]
        [Range(1000000L, 999999999999999L, ErrorMessage = "Телефонът трябва да е цяло число между 7 и 15 цифри.")]
        [Display(Name = "Телефон")]
        public long Phone { get; set; }

        // Адрес за доставка — задължително поле
        // [Display] задава етикет "Адрес" за показване във формата
        // [RegularExpression] позволява букви, цифри, интервали, запетая, точка, тире и №
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Адресът трябва да е между 5 и 300 символа.")]
        [RegularExpression(@"^[А-Яа-яA-Za-z0-9\s\.,\-№]+$", ErrorMessage = "Адресът може да съдържа само букви, цифри, интервали, запетая, точка, тире и №.")]
        [Display(Name = "Адрес")]
        public string Address { get; set; } = string.Empty;

        // Град за доставка — задължително поле
        // [Display] задава етикет "Град" за показване във формата
        // [RegularExpression] позволява само букви (кирилица и латиница), интервали и тирета
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Градът трябва да е между 2 и 100 символа.")]
        [RegularExpression(@"^[А-Яа-яA-Za-z\s\-]+$", ErrorMessage = "Градът може да съдържа само букви, интервали и тирета.")]
        [Display(Name = "Град")]
        public string City { get; set; } = string.Empty;

        // Артикули от кошницата
        // Списък с артикулите, които потребителят закупува; инициализира се като празен списък
        public List<CartItem> Items { get; set; } = new();

        // Обща сума
        // Крайната сума за плащане на поръчката
        public decimal Total { get; set; }
    }
}
