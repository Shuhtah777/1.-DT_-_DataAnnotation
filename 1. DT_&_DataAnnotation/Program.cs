using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ======================
        // 1) Тестові кейси
        // ======================
        Console.WriteLine("=== Тест кейс 1: Валідні дані ===");
        var valid = new RegisterDto
        {
            Email = "user@example.com",
            Password = "MyStrongPassword123",
            ConfirmPassword = "MyStrongPassword123",
            DisplayName = "User",
            Age = 25
        };
        PrintValidation(valid);

        Console.WriteLine("\n=== Тест кейс 2: Невалідний email + короткий пароль ===");
        var invalid = new RegisterDto
        {
            Email = "bad-email",
            Password = "123",
            ConfirmPassword = "12",
            DisplayName = "User",
            Age = 25
        };
        PrintValidation(invalid);

        Console.WriteLine("\n=== Тест кейс 3: Порожні обов'язкові поля ===");
        var empty = new RegisterDto();
        PrintValidation(empty);


        // ======================
        // 2) Інтерактивний режим
        // ======================
        Console.WriteLine("\n=== Інтерактивна реєстрація ===");

        var userInput = new RegisterDto();

        Console.Write("Введіть Email: ");
        userInput.Email = Console.ReadLine();

        Console.Write("Введіть пароль: ");
        userInput.Password = ReadPassword();

        Console.Write("Повторіть пароль: ");
        userInput.ConfirmPassword = ReadPassword();

        Console.Write("Введіть DisplayName (необов'язково): ");
        userInput.DisplayName = Console.ReadLine();

        Console.Write("Введіть вік (необов'язково): ");
        string ageInput = Console.ReadLine();
        if (int.TryParse(ageInput, out int parsedAge))
            userInput.Age = parsedAge;

        Console.WriteLine("\n=== Результат валідації ===");
        PrintValidation(userInput);

        Console.WriteLine("\nНатисніть Enter для завершення...");
        Console.ReadLine();
    }

    static void PrintValidation(RegisterDto dto)
    {
        var errors = ValidatorService.Validate(dto);

        if (errors.Count == 0)
        {
            Console.WriteLine("✅ Дані валідні. Помилок немає.");
        }
        else
        {
            Console.WriteLine("❌ Знайдено помилки:");
            foreach (var error in errors)
                Console.WriteLine(" - " + error);
        }
    }

    // Метод прихованого введення паролю
    static string ReadPassword()
    {
        string password = "";
        ConsoleKey key;
        do
        {
            var keyInfo = Console.ReadKey(intercept: true);
            key = keyInfo.Key;

            if (key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[0..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                password += keyInfo.KeyChar;
                Console.Write("*"); // маскуємо пароль
            }

        } while (key != ConsoleKey.Enter);

        Console.WriteLine();
        return password;
    }
}
