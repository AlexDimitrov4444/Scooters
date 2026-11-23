using System.ComponentModel.DataAnnotations;

namespace Scooters.Models
{
    // View model за страницата за плащане / завършване на поръчка
    // Съдържа данните за доставка, въведени от потребителя, и обобщение на кошницата
    public class CheckoutViewModel
    {
        // Име на получателя — задължително поле
        // [Display] задава етикет "Три имена" за показване във формата
        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Три имена")]
        public string FullName { get; set; } = string.Empty;

        // Телефон за връзка — задължително поле
        // [Display] задава етикет "Телефон" за показване във формата
        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        // Адрес за доставка — задължително поле
        // [Display] задава етикет "Адрес" за показване във формата
        [Required(ErrorMessage = "Полето е задължително.")]
        [Display(Name = "Адрес")]
        public string Address { get; set; } = string.Empty;

        // Град за доставка — задължително поле
        // [Display] задава етикет "Град" за показване във формата
        [Required(ErrorMessage = "Полето е задължително.")]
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
