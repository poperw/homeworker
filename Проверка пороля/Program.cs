using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Проверка_пороля
{
    internal class Program
    {
        static bool CheckLength(string password)
        {
            return password.Length >= 8;
        }
        static bool HasDigit(string password)
        {
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }
        static bool HasUppercase(string password)
        {
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    return true;
            }
            return false;
        }
        static bool IsPasswordStrong(string password)
        {
            return CheckLength(password) &&
                   HasDigit(password) &&
                   HasUppercase(password);
        }
        static void PrintReport(string password)
        {
            bool length = CheckLength(password);
            bool digit = HasDigit(password);
            bool upper = HasUppercase(password);

            Console.WriteLine("\nПроверка пароля:");
            Console.WriteLine($"Длина не менее 8 символов: {(length ? "Да" : "Нет")}");
            Console.WriteLine($"Есть цифра: {(digit ? "ДА" : "Нет")}");
            Console.WriteLine($"Есть заглавная буква: {(upper ? "Да" : "Нет")}");

            if (IsPasswordStrong(password))
                Console.WriteLine("\nПароль надёжный. Его можно использовать");
            else
                Console.WriteLine("\nПароль ненадёжный. Его нельзя использовать");
        }

        static void Main(string[] args)
        {
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();

            PrintReport(password);
        }
    }
}
