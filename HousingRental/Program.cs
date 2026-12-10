using System;
using System.Text;

namespace HousingRental
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] rentPrices = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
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
                        ShowRoomsTable();
                        Pause();
                        break;
                    case "4":
                        double newPrice = ReadDouble("Введіть ціну оренди (грн, від 1000 до 500000): ", 1000.0, 500000.0);
                        AddPrice(rentPrices, ref count, newPrice, Capacity);
                        Console.WriteLine($"Кількість записів у Main після додавання: {count}");
                        Pause();
                        break;
                    case "5":
                        PrintPrices(rentPrices, count);
                        Pause();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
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
            Console.WriteLine("4 - додати ціну оренди");
            Console.WriteLine("5 - показати всі ціни оренди");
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
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть дійсне число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }
        static double CalculateRent(double area, double pricePerSqm)
        {
            return area * pricePerSqm;
        }
        static void ShowRentTable()
        {
            Console.WriteLine("Вартість оренди залежно від площі\n");
            double from = ReadDouble("Початкова площа (м², від 10 до 500): ", 10.0, 500.0);
            double to = ReadDouble($"Кінцева площа (м², від {from} до 1000): ", from, 1000.0);
            double step = ReadDouble("Крок зміни площі (від 0,5 до 100): ", 0.5, 100.0);
            Console.WriteLine();
            PrintRentTable(from, to, step);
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
            int rows = ReadInt("Кількість районів (рядків, від 1 до 20): ", 1, 20);
            int cols = ReadInt("Кількість варіантів кімнат (стовпців, від 1 до 10): ", 1, 10);
            Console.WriteLine();
            PrintRoomsTable(rows, cols);
        }
        static void PrintRoomsTable(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
            {
                Console.WriteLine("Немає даних для виведення.");
                return;
            }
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
        static void AddPrice(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає: масив заповнений.");
                return;
            }
            values[count] = newValue;
            count++;
            Console.WriteLine($"Додано запис №{count}: {newValue:F2} грн.");
        }
        static void PrintPrices(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список цін оренди порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Ціна оренди, грн",16}");
            Console.WriteLine("-----+------------------");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],16:F2}");
            }
        }
    }
}