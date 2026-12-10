using System;
using System.Globalization;
using System.Text;
namespace HousingRental
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            const int Capacity = 100;
            int[] ids = new int[Capacity];
            string[] addresses = new string[Capacity];
            int[] rooms = new int[Capacity];
            double[] areas = new double[Capacity];
            int[] floors = new int[Capacity];
            double[] monthlyPrices = new double[Capacity];
            DateTime[] publishDates = new DateTime[Capacity];
            bool[] isRented = new bool[Capacity];
            int[] districtIds = new int[Capacity];
            int count = 0;
            int nextId = 1;
            bool running = true;
            while (running)
            {
                SafeClear();
                PrintMenu();
                Console.Write("\nВаш вибір: ");
                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Виведення таблиці: поки не зроблено.");
                        Pause();
                        break;
                    case "2":
                        AddListing(
                            ids, addresses, rooms, areas, floors,
                            monthlyPrices, publishDates, isRented, districtIds,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        Console.WriteLine("Цей пункт меню поки не зроблено.");
                        Pause();
                        break;

                    case "10":
                        Console.WriteLine("Заповнення тестовими даними: поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Завершення роботи програми.");
                        break;
                    default:
                        Console.WriteLine("Невідомий пункт меню. Оберіть число від 0 до 10.");
                        Pause();
                        break;
                }
            }
        }
        static void PrintMenu()
        {
            Console.WriteLine("=== Оренда житла (Варіант 27) ===");
            Console.WriteLine("1  — показати всі оголошення        6  — зведена таблиця");
            Console.WriteLine("2  — додати оголошення              7  — зберегти у файл");
            Console.WriteLine("3  — знайти за умовою               8  — завантажити з файлу");
            Console.WriteLine("4  — змінити оголошення             9  — експорт у CSV");
            Console.WriteLine("5  — видалити оголошення            10 — заповнити тестовими даними");
            Console.WriteLine("0  — вихід");
        }
        static void AddListing(
            int[] ids,
            string[] addresses,
            int[] rooms,
            double[] areas,
            int[] floors,
            double[] monthlyPrices,
            DateTime[] publishDates,
            bool[] isRented,
            int[] districtIds,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене (максимум 100 записів). Додавання неможливе.");
                return;
            }

            Console.WriteLine("= Додавання нового оголошення=");
            // Спершу збираємо всі поля у локальні змінні
            string address = ReadText("Адреса (мін. 2 символи): ", 2);
            int roomCount = ReadInt("Кількість кімнат (1-20): ", 1, 20);
            double area = ReadDouble("Площа, м2 (10-1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1-50): ", 1, 50);
            double price = ReadDouble("Ціна за місяць, грн (1000-1000000): ", 1000, 1000000);
            DateTime publishDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool rented = ReadBool("Чи здано зараз (так/ні): ");
            int districtId = ReadInt("Код району з довідника (1-5): ", 1, 5);
            ids[count] = nextId;
            addresses[count] = address;
            rooms[count] = roomCount;
            areas[count] = area;
            floors[count] = floor;
            monthlyPrices[count] = price;
            publishDates[count] = publishDate;
            isRented[count] = rented;
            districtIds[count] = districtId;

            count++;
            nextId++;

            Console.WriteLine($"\nДодано оголошення №{ids[count - 1]}.");
        }

        static string ReadText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (input.Length >= minLength)
                {
                    return input;
                }
                Console.WriteLine($"Помилка: рядок не може бути порожнім і має містити щонайменше {minLength} символи.");
            }
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Помилка: потрібне число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime date))
                {
                    if (date.Year >= 2000 && date <= DateTime.Today)
                    {
                        return date;
                    }

                    Console.WriteLine($"Помилка: дата має бути від 01.01.2000 до {DateTime.Today:dd.MM.yyyy}.");
                }
                else
                {
                    Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр (наприклад, 15.10.2026).");
                }
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

                if (input == "так")
                {
                    return true;
                }

                if (input == "ні")
                {
                    return false;
                }

                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey(true);
        }

        static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                Console.WriteLine();
            }
        }
    }
}