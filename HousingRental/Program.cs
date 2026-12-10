using System;
using System.Text;

namespace HousingRental
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.WriteLine("Оренда житла");
                Console.WriteLine("1 - довідка про тему");
                Console.WriteLine("2 - таблиця вартості оренди від площі");
                Console.WriteLine("3 - таблиця квартир по районах");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowRentTable();
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема 27: Оренда житла");
            Console.WriteLine("Головна сутність: Оголошення");
            Console.WriteLine("Довідник: Район");
            Console.WriteLine("Підсумок: середня ціна за квадратний метр по районах\n");

            Console.WriteLine("Поля сутності Оголошення:");
            Console.WriteLine("1. int код");
            Console.WriteLine("2. string адреса");
            Console.WriteLine("3. int кількість кімнат");
            Console.WriteLine("4. double площа");
            Console.WriteLine("5. int поверх");
            Console.WriteLine("6. double ціна за місяць");
            Console.WriteLine("7. DateTime дата публікації");
            Console.WriteLine("8. bool чи здано");
            Console.WriteLine("9. int код (район з довідника)");
        }

        static void ShowRentTable()
        {
            Console.WriteLine("Вартість оренди залежно від площі\n");

            double from = 30.0;
            double to = 47.5;
            double step = 2.5;

            Console.WriteLine($"{"Площа",10}{"Ціна",12}");

            for (double area = from; area <= to + 1e-9; area += step)
            {
                double price = area * 200;
                Console.WriteLine($"{area,10:F2}{price,12:F2}");
            }
        }
    }
}