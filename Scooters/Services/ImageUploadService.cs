namespace Scooters.Services
{
    // ImageUploadService се грижи за записването на качени от потребителя изображения
    // във физическата папка wwwroot/images и връща техния относителен URL.
    public class ImageUploadService
    {
        // Набор от позволените файлови разширения (без значение от регистъра).
        // HashSet дава бърза проверка дали дадено разширение е в списъка.
        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".jfif" };

        // Максимален позволен размер на файла: 5 MB (5 * 1024 * 1024 байта)
        private const long MaxBytes = 5 * 1024 * 1024;

        // Достъп до средата на приложението — използваме WebRootPath (папката wwwroot)
        private readonly IWebHostEnvironment _environment;

        // Зависимостта IWebHostEnvironment се подава чрез dependency injection
        public ImageUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        // Записва каченото изображение и връща наредена двойка (URL, съобщение за грешка).
        // Правило: при успех грешката е null, при неуспех URL е null.
        // Ако няма подаден файл (или е с дължина 0) — не прави нищо и връща (null, null).
        public async Task<(string? Url, string? Error)> SaveAsync(IFormFile? imageFile)
        {
            // Липсващ или празен файл — връщаме без промяна (null, null)
            if (imageFile == null || imageFile.Length == 0)
            {
                return (null, null);
            }

            // Проверка за максималния размер — файлове над 5 MB се отхвърлят
            if (imageFile.Length > MaxBytes)
            {
                return (null, "Снимката трябва да е до 5 MB.");
            }

            // Извличаме разширението и проверяваме дали е сред позволените
            var extension = Path.GetExtension(imageFile.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            {
                return (null, "Позволени формати: JPG, PNG, GIF, WEBP.");
            }

            // Папката, в която пазим снимките: wwwroot/images
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            // Уникално име на файла (GUID) + разширение с малки букви,
            // за да се избегне презаписване при еднакви имена от потребителя
            var uniqueFileName = Guid.NewGuid().ToString("N") + extension.ToLowerInvariant();
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Създаваме файла и копираме съдържанието на качения файл в него
            await using var fileStream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(fileStream);

            // Връщаме относителния URL, който сочи към записаната снимка
            return ("/images/" + uniqueFileName, null);
        }
    }
}
