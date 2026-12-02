using System;

namespace Employees_Small_App
{
    // 3. Input Helper Class
    public static class InputHelper
    {
        public static T ReadValidInput<T>(
            string prompt,
            Func<string, (bool IsValid, T Value, string ErrorMessage)> validator)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                var result = validator(input);

                if (result.IsValid)
                {
                    return result.Value;
                }

                Console.WriteLine($"[ERROR] {result.ErrorMessage}\n");
            }
        }
    }
}
