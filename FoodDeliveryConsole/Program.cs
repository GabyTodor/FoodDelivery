using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace FoodDelivery.Ordering.ConsoleClient;

public record InputOrderLineDto(string ProductCode, int Quantity);
public record InputOrderDto(string CustomerCode, string DeliveryAddress, List<InputOrderLineDto> Lines);

internal class Program
{
    // regex pentru cod produs: FD + 5 cifre
    private static readonly Regex ProductCodePattern = new(@"^FD[0-9]{5}$", RegexOptions.Compiled);

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Food Delivery Ordering Console ===");
        //Console.WriteLine();

        // 1. Citim datele generale ale comenzii
        var customerCode = ReadNonEmptyString("Customer code (ex: CUST1): ");
        var deliveryAddress = ReadNonEmptyString("Delivery address: ");

        // 2. Numarul de produse
        int lineCount = ReadPositiveInt("Cate produse vrei sa adaugi? ");

        var lines = new List<InputOrderLineDto>();

        // 3. Pentru fiecare produs, validam cod + cantitate
        for (int i = 0; i < lineCount; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"--- Produs #{i + 1} ---");

            var productCode = ReadValidProductCode("Product code (ex: FD00001): ");
            int quantity = ReadPositiveInt("Quantity: ");

            lines.Add(new InputOrderLineDto(productCode, quantity));
        }

        var order = new InputOrderDto(customerCode, deliveryAddress, lines);
        // Adapteaza portul la ce foloseste Ordering.API
        var baseAddress = new Uri("https://localhost:44305");

        using var client = new HttpClient { BaseAddress = baseAddress };

        Console.WriteLine();
        Console.WriteLine("Trimit comanda la Ordering.API...");

        var response = await client.PostAsJsonAsync("/Orders", order);

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Comanda a fost plasata cu succes!");
            Console.WriteLine("Raspuns de la API:");
            Console.WriteLine(json);
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Eroare ({(int)response.StatusCode}): {response.ReasonPhrase}");
            Console.WriteLine(error);
        }

        Console.WriteLine();
        Console.WriteLine("Apasa Enter pentru inchidere...");
        Console.ReadLine();
    }
    

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Valoare obligatorie. Incearca din nou.");
            Console.ResetColor();
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine();

            if (int.TryParse(raw, out var value) && value > 0)
                return value;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Te rog introdu un numar intreg pozitiv (> 0).");
            Console.ResetColor();
        }
    }

    private static string ReadValidProductCode(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var code = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            if (ProductCodePattern.IsMatch(code))
                return code;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Cod invalid. Format corect: FD urmat de 5 cifre (ex: FD00001).");
            Console.ResetColor();
            
        }
    }
}
