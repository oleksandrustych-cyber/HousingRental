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
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowRentTable(); Pause(); break;
                    case "3": ShowRoomsTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("Оренда житла");
            Console.WriteLine("1 - довідка про тему");
            Console.WriteLine("2 - таблиця вартості оренди від площі");
            Console.WriteLine("3 - таблиця квартир по районах");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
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
        static double CalculateRent(double area, double pricePerSqm)
        {
            return area * pricePerSqm;
        }
        static void ShowRentTable()
        {
            Console.WriteLine("Вартість оренди залежно від площі\n");
            PrintRentTable(30.0, 47.5, 2.5);
        }
        static void PrintRentTable(double from, double to, double step)
        {
            if (step <= 0 || from > to)
            {
                Console.WriteLine("Помилка: некоректні межі або крок табулювання.");
                return;
            }
            double pricePerSqm = 200.0;
            Console.WriteLine($"{"Площа",9}{"Ціна",12}");

            for (double area = from; area <= to + 1e-9; area += step)
            {
                double price = CalculateRent(area, pricePerSqm);
                Console.WriteLine($"{area,9:F2}{price,12:F2}");
            }
        }
        static void ShowRoomsTable()
        {
            Console.WriteLine("Кількість квартир по районах\n");
            Console.Write("Кількість районів (рядків): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: введіть число більше нуля.");
                return;
            }
            Console.Write("Кількість варіантів кімнат (стовпців): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: введіть число більше нуля.");
                return;
            }
            Console.WriteLine();

            Console.Write($"{"",-10}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{col + " кімн.",10}");
            }
            Console.WriteLine($"{"Разом",10}");

            for (int row = 1; row <= rows; row++)
            {
                int rowSum = 0;
                Console.Write($"{"Район " + row,-10}");

                for (int col = 1; col <= cols; col++)
                {
                    int count = row + col;
                    rowSum += count;
                    Console.Write($"{count,10}");
                }

                Console.WriteLine($"{rowSum,10}");
            }

            Console.Write($"{"Разом",-10}");
            int total = 0;

            for (int col = 1; col <= cols; col++)
            {
                int colSum = 0;
                for (int row = 1; row <= rows; row++)
                {
                    colSum += row + col;
                }
                total += colSum;
                Console.Write($"{colSum,10}");
            }

            Console.WriteLine($"{total,10}");
        }
    }
}