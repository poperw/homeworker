using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Кофеощцытмтьцмщштцм0штцмт
{
    internal class Program
    {
        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;

        static void Main(string[] args)
        {
            Menu();
        }
        static void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n=== КОФЕМАШИНА ===");
                Console.WriteLine("1. Эспрессо");
                Console.WriteLine("2. Латте");
                Console.WriteLine("3. Капучино");
                Console.WriteLine("4. Добавить сахар");
                Console.WriteLine("5. Показать остатки");
                Console.WriteLine("6. Заправить кофемашину");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": MakeEspresso(); break;
                    case "2": MakeLatte(); break;
                    case "3": MakeCappuccino(); break;
                    case "4": AddSugar(); break;
                    case "5": ShowResources(); break;
                    case "6": Refill(); break;
                    case "7": return;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
            }
        }
        static void MakeEspresso()
        {
            if (CheckResources(1, 0, 0))
                CookDrink(1, 0, 0, "Эспрессо");
        }
        static void MakeLatte()
        {
            if (CheckResources(1, 2, 0))
                CookDrink(1, 2, 0, "Латте");
        }
        static void MakeCappuccino()
        {
            if (CheckResources(1, 1, 0))
                CookDrink(1, 1, 0, "Капучино");
        }
        static void AddSugar()
        {
            if (CheckResources(0, 0, 1))
            {
                sugar--;
                Console.WriteLine("Сахар добавлен");
            }
        }
        static bool CheckResources(int needCoffee, int needMilk, int needSugar)
        {
            if (coffee < needCoffee)
            {
                Console.WriteLine("Недостаточно кофе!");
                return false;
            }
            if (milk < needMilk)
            {
                Console.WriteLine("Недостаточно молока!");
                return false;
            }
            if (sugar < needSugar)
            {
                Console.WriteLine("Недостаточно сахара!");
                return false;
            }
            return true;
        }
        static void CookDrink(int c, int m, int s, string name)
        {
            coffee -= c;
            milk -= m;
            sugar -= s;

            Console.WriteLine($"Ваш напиток готов: {name}");
        }
        static void ShowResources()
        {
            Console.WriteLine("\nОстатки:");
            Console.WriteLine($"Кофе: {coffee}");
            Console.WriteLine($"Молоко: {milk}");
            Console.WriteLine($"Сахар: {sugar}");
        }
        static void Refill()
        {
            coffee = 10;
            milk = 5;
            sugar = 15;
            Console.WriteLine("Кофемашина заправлена");
        }
    }
}
