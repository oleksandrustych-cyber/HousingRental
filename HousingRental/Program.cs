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
                        PrintAllListings(
                            ids, addresses, rooms, areas, floors,
                            monthlyPrices, publishDates, isRented, districtIds, count);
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
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "10":
                        SeedTestListings(
                            ids, addresses, rooms, areas, floors,
                            monthlyPrices, publishDates, isRented, districtIds,
                            ref count, ref nextId, Capacity);
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Вихід з програми.");
                        break;

                    default:
                        Console.WriteLine("Невірний пункт меню. Оберіть від 0 до 10.");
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
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            Console.WriteLine("= Нове оголошення =");
            string address = ReadText("Адреса (мін. 2 символи): ", 2);
            int roomCount = ReadInt("Кількість кімнат (1-20): ", 1, 20);
            double area = ReadDouble("Площа, м2 (10-1000): ", 10, 1000);
            int floor = ReadInt("Поверх (1-50): ", 1, 50);
            double price = ReadDouble("Ціна за місяць, грн (1000-1000000): ", 1000, 1000000);
            DateTime publishDate = ReadDate("Дата публікації (дд.мм.рррр): ");
            bool rented = ReadBool("Чи здано (так/ні): ");
            int districtId = ReadInt("Код району (1-5): ", 1, 5);

            // Записуємо в масиви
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
        
        static void PrintAllListings(
            int[] ids,
            string[] addresses,
            int[] rooms,
            double[] areas,
            int[] floors,
            double[] monthlyPrices,
            DateTime[] publishDates,
            bool[] isRented,
            int[] districtIds,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine(
                $"{"№",3} | {"Адреса",-24} | {"Кімн",4} | {"Площа",7} | {"Пов",3} | {"Ціна, грн",10} | {"Дата",10} | {"Здано",5} | {"Район",5}");
            Console.WriteLine(new string('-', 95));

            for (int i = 0; i < count; i++)
            {
                string rentedMark = isRented[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{ids[i],3} | {addresses[i],-24} | {rooms[i],4} | {areas[i],7:F1} | {floors[i],3} | {monthlyPrices[i],10:F2} | {publishDates[i],10:dd.MM.yyyy} | {rentedMark,5} | {districtIds[i],5}");
            }

            Console.WriteLine($"\nЗаписів: {count}.");
            
            double overallAvgPerSqm = CalculateAveragePricePerSqm(monthlyPrices, areas, count);
            Console.WriteLine($"Загальна середня ціна за м2: {overallAvgPerSqm:F2} грн/м2.");
            Console.WriteLine("Середня ціна за м2 по районах:");

            for (int districtCode = 1; districtCode <= 5; districtCode++)
            {
                double districtAvg = CalculateAveragePricePerSqmByDistrict(
                    monthlyPrices, areas, districtIds, count, districtCode);

                if (districtAvg > 0)
                {
                    Console.WriteLine($"  Район #{districtCode}: {districtAvg:F2} грн/м2");
                }
            }
        }

        // Середня ціна за м2 загалом
        static double CalculateAveragePricePerSqm(double[] monthlyPrices, double[] areas, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            double totalPrice = 0;
            double totalArea = 0;

            for (int i = 0; i < count; i++)
            {
                totalPrice += monthlyPrices[i];
                totalArea += areas[i];
            }

            if (totalArea == 0)
            {
                return 0;
            }

            return totalPrice / totalArea;
        }

        // Середня ціна за м2 для одного району
        static double CalculateAveragePricePerSqmByDistrict(
            double[] monthlyPrices,
            double[] areas,
            int[] districtIds,
            int count,
            int targetDistrictId)
        {
            if (count == 0)
            {
                return 0;
            }

            double totalPrice = 0;
            double totalArea = 0;

            for (int i = 0; i < count; i++)
            {
                if (districtIds[i] == targetDistrictId)
                {
                    totalPrice += monthlyPrices[i];
                    totalArea += areas[i];
                }
            }

            if (totalArea == 0)
            {
                return 0;
            }

            return totalPrice / totalArea;
        }

        // Готові тестові записи
        static void SeedTestListings(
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
            string[] sampleAddresses =
            {
                "вул. Корзо, 12",
                "пр. Свободи, 34",
                "вул. Минайська, 18",
                "вул. Капушанська, 45",
                "вул. Собранецька, 80",
                "вул. Легоцького, 25"
            };
            int[] sampleRooms = { 2, 1, 3, 2, 1, 2 };
            double[] sampleAreas = { 54.5, 38.0, 76.0, 50.0, 40.0, 62.0 };
            int[] sampleFloors = { 3, 5, 4, 2, 7, 6 };
            double[] samplePrices = { 14500, 10500, 18000, 12000, 13000, 15500 };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 10, 10),
                new DateTime(2026, 10, 15),
                new DateTime(2026, 10, 20),
                new DateTime(2026, 11, 1),
                new DateTime(2026, 11, 12),
                new DateTime(2026, 11, 25)
            };
            bool[] sampleRented = { false, true, false, false, true, false };
            int[] sampleDistricts = { 1, 2, 3, 2, 1, 4 };
            int added = 0;
            for (int i = 0; i < sampleAddresses.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Сховище заповнене, решту не додано.");
                    break;
                }
                ids[count] = nextId;
                addresses[count] = sampleAddresses[i];
                rooms[count] = sampleRooms[i];
                areas[count] = sampleAreas[i];
                floors[count] = sampleFloors[i];
                monthlyPrices[count] = samplePrices[i];
                publishDates[count] = sampleDates[i];
                isRented[count] = sampleRented[i];
                districtIds[count] = sampleDistricts[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього: {count}.");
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

                Console.WriteLine($"Потрібно щонайменше {minLength} символи.");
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

                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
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

                Console.WriteLine($"Потрібне число від {min} до {max}.");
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

                    Console.WriteLine($"Дата має бути від 01.01.2000 до {DateTime.Today:dd.MM.yyyy}.");
                }
                else
                {
                    Console.WriteLine("Введіть дату у форматі дд.мм.рррр.");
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

                Console.WriteLine("Введіть «так» або «ні».");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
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