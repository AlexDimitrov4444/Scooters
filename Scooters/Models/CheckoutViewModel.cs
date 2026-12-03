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

        // Телефон за връзка — низ, за да се запази водещата 0 (напр. 0888888888)
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(16, MinimumLength = 9, ErrorMessage = "Телефонът трябва да е между 9 и 16 символа.")]
        [RegularExpression(DeliveryValidation.PhonePattern, ErrorMessage = DeliveryValidation.PhoneMessage)]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        // Адрес за доставка — структуриран български адрес, не произволен текст
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Адресът трябва да е между 5 и 300 символа.")]
        [RegularExpression(DeliveryValidation.AddressPattern, ErrorMessage = DeliveryValidation.AddressMessage)]
        [Display(Name = "Адрес")]
        public string Address { get; set; } = string.Empty;

        // Град за доставка — задължително поле
        // [Display] задава етикет "Град" за показване във формата
        // [RegularExpression] позволява само букви (кирилица и латиница), интервали и тирета
        [Required(ErrorMessage = "Полето е задължително.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Градът трябва да е между 2 и 100 символа.")]
        [RegularExpression(DeliveryValidation.CityPattern, ErrorMessage = DeliveryValidation.CityMessage)]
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
