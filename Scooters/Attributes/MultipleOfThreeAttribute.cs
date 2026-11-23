using System.ComponentModel.DataAnnotations;

namespace Scooters.Attributes
{
    // Персонализиран атрибут за валидация (наследява ValidationAttribute).
    // Използва се за валидиране на числови стойности, които трябва да се делят на 3.
    public class MultipleOfThreeAttribute : ValidationAttribute
    {
        // Проверява дали подадената стойност е цяло число, кратно на 3.
        // Параметър: value — стойността за валидиране (може да е null).
        // Връща bool — true при валидна стойност, false във всички останали случаи.
        public override bool IsValid(object? value)
        {
            // Проверяваме дали стойността е от тип int
            if (value is int intValue)
            {
                // Валидна е, ако остатъкът при деление на 3 е 0
                return intValue % 3 == 0;
            }
            // Ако не е int (например null или друг тип) — стойността е невалидна
            return false;
        }
    }
}
