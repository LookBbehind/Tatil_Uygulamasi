using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

class Holiday
{
    public string date { get; set; }
    public string localName { get; set; }
    public string name { get; set; }
    public string countryCode { get; set; }
    public bool @fixed { get; set; }
    public bool global { get; set; }
}

class PublicHolidayTracker
{
    private static readonly HttpClient client = new HttpClient();
    private static Dictionary<int, List<Holiday>> holidayCache = new Dictionary<int, List<Holiday>>();
    private static readonly int[] years = { 2023, 2024, 2025 };

    static async Task Main(string[] args)
    {
        Console.WriteLine("Tatil verileri yükleniyor...\n");
        await LoadAllHolidays();
        Console.WriteLine("Veriler başarıyla yüklendi!\n");

        bool running = true;
        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowHolidaysByYear();
                    break;
                case "2":
                    SearchByDate();
                    break;
                case "3":
                    SearchByName();
                    break;
                case "4":
                    ShowAllHolidays();
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("\nProgram sonlandırılıyor. İyi günler!");
                    break;
                default:
                    Console.WriteLine("\nGeçersiz seçim! Lütfen 1-5 arasında bir sayı girin.\n");
                    break;
            }

            if (running && choice != "5")
            {
                Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("===== PublicHolidayTracker =====");
        Console.WriteLine("1. Tatil listesini göster (yıl seçmeli)");
        Console.WriteLine("2. Tarihe göre tatil ara (gg-aa formatı)");
        Console.WriteLine("3. İsme göre tatil ara");
        Console.WriteLine("4. Tüm tatilleri 3 yıl boyunca göster (2023–2025)");
        Console.WriteLine("5. Çıkış");
        Console.Write("\nSeçiminiz: ");
    }

    static async Task LoadAllHolidays()
    {
        foreach (int year in years)
        {
            try
            {
                string url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/TR";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonData = await response.Content.ReadAsStringAsync();
                List<Holiday> holidays = JsonSerializer.Deserialize<List<Holiday>>(jsonData);
                holidayCache[year] = holidays;

                Console.WriteLine($"{year} yılı verileri yüklendi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{year} yılı verileri yüklenirken hata: {ex.Message}");
            }
        }
    }

    static void ShowHolidaysByYear()
    {
        Console.Write("\nYıl seçin (2023, 2024, 2025): ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int year) && holidayCache.ContainsKey(year))
        {
            Console.WriteLine($"\n{year} Yılı Resmi Tatilleri:");
            Console.WriteLine(new string('-', 80));

            foreach (var holiday in holidayCache[year])
            {
                Console.WriteLine($"Tarih: {holiday.date}");
                Console.WriteLine($"Tatil Adı: {holiday.localName}");
                Console.WriteLine($"İngilizce: {holiday.name}");
                Console.WriteLine($"Sabit Tatil: {(holiday.@fixed ? "Evet" : "Hayır")}");
                Console.WriteLine($"Genel Tatil: {(holiday.global ? "Evet" : "Hayır")}");
                Console.WriteLine(new string('-', 80));
            }

            Console.WriteLine($"\nToplam {holidayCache[year].Count} tatil bulundu.");
        }
        else
        {
            Console.WriteLine("\nGeçersiz yıl! Lütfen 2023, 2024 veya 2025 girin.");
        }
    }

    static void SearchByDate()
    {
        Console.Write("\nTarih girin (gg-aa formatında, örnek: 01-01): ");
        string input = Console.ReadLine();

        string[] parts = input.Split('-');
        if (parts.Length != 2)
        {
            Console.WriteLine("\nGeçersiz format! Lütfen gg-aa formatında girin (örnek: 01-01)");
            return;
        }

        string day = parts[0].PadLeft(2, '0');
        string month = parts[1].PadLeft(2, '0');
        string searchPattern = $"-{month}-{day}";

        Console.WriteLine($"\n{input} Tarihindeki Tatiller:");
        Console.WriteLine(new string('-', 80));

        bool found = false;
        foreach (var yearData in holidayCache)
        {
            var matchingHolidays = yearData.Value.Where(h => h.date.Contains(searchPattern)).ToList();
            foreach (var holiday in matchingHolidays)
            {
                found = true;
                Console.WriteLine($"Yıl: {yearData.Key}");
                Console.WriteLine($"Tarih: {holiday.date}");
                Console.WriteLine($"Tatil Adı: {holiday.localName}");
                Console.WriteLine($"İngilizce: {holiday.name}");
                Console.WriteLine(new string('-', 80));
            }
        }

        if (!found)
        {
            Console.WriteLine("Bu tarihte tatil bulunamadı.");
        }
    }

    static void SearchByName()
    {
        Console.Write("\nTatil adı girin (kısmi arama yapılabilir): ");
        string searchTerm = Console.ReadLine().ToLower();

        Console.WriteLine($"\n'{searchTerm}' İçeren Tatiller:");
        Console.WriteLine(new string('-', 80));

        bool found = false;
        foreach (var yearData in holidayCache)
        {
            var matchingHolidays = yearData.Value.Where(h =>
                h.localName.ToLower().Contains(searchTerm) ||
                h.name.ToLower().Contains(searchTerm)
            ).ToList();

            foreach (var holiday in matchingHolidays)
            {
                found = true;
                Console.WriteLine($"Yıl: {yearData.Key}");
                Console.WriteLine($"Tarih: {holiday.date}");
                Console.WriteLine($"Tatil Adı: {holiday.localName}");
                Console.WriteLine($"İngilizce: {holiday.name}");
                Console.WriteLine(new string('-', 80));
            }
        }

        if (!found)
        {
            Console.WriteLine("Bu isimle eşleşen tatil bulunamadı.");
        }
    }

    static void ShowAllHolidays()
    {
        Console.WriteLine("\nTüm Yıllar İçin Resmi Tatiller (2023–2025):");
        Console.WriteLine(new string('=', 80));

        int totalCount = 0;
        foreach (var year in years)
        {
            if (holidayCache.ContainsKey(year))
            {
                Console.WriteLine($"\n{year} YILI:");
                Console.WriteLine(new string('-', 80));

                foreach (var holiday in holidayCache[year])
                {
                    Console.WriteLine($"Tarih: {holiday.date} | {holiday.localName}");
                    totalCount++;
                }
            }
        }

        Console.WriteLine(new string('=', 80));
        Console.WriteLine($"\nToplam {totalCount} tatil listelendi.");
    }
}