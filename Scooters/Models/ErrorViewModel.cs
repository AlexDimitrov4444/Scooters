namespace Scooters.Models
{
    // View model за страницата за грешка
    public class ErrorViewModel
    {
        // Идентификатор на заявката, при която е възникнала грешката (може да бъде null)
        public string? RequestId { get; set; }

        // Дали да се показва идентификаторът на заявката (true, ако RequestId не е null или празен)
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
