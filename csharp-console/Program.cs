using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

class QrCodeGenerator
{
    private static readonly HttpClient client = new HttpClient();
    private const string QR_API_URL = "https://api.qrserver.com/v1/create-qr-code/";

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== QR Koda Veidotājs ===\n");

        string data = GetUserInput("Ievadiet tekstu, URL vai e-pastu: ");
        if (string.IsNullOrWhiteSpace(data))
        {
            Console.WriteLine("Kļūda: Teksts nevar būt tukšs!");
            return;
        }

        int size = GetImageSize();

        try
        {
            await GenerateAndSaveQrCode(data, size);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKļūda: {ex.Message}");
        }
    }

    static string GetUserInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    static int GetImageSize()
    {
        Console.WriteLine("\nIzmēru opcijas:");
        Console.WriteLine("1 - 150x150");
        Console.WriteLine("2 - 250x250 (noklusējums)");
        Console.WriteLine("3 - 350x350");
        Console.WriteLine("4 - 500x500");

        Console.Write("Izvēlieties izmēru (1-4): ");
        string choice = Console.ReadLine() ?? "2";

        return choice switch
        {
            "1" => 150,
            "3" => 350,
            "4" => 500,
            _ => 250
        };
    }

    static async Task GenerateAndSaveQrCode(string data, int size)
    {
        string encodedData = HttpUtility.UrlEncode(data);
        string apiUrl = $"{QR_API_URL}?data={encodedData}&size={size}x{size}";

        Console.WriteLine($"\nGenērē QR kodu ({size}x{size})...");

        using (HttpResponseMessage response = await client.GetAsync(apiUrl))
        {
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API atbildēja ar kļūdu: {response.StatusCode}");
            }

            byte[] imageBytes = await response.Content.ReadAsByteArrayAsync();

            string fileName = $"qr-code-{DateTime.Now:yyyyMMdd-HHmmss}.png";
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

            await File.WriteAllBytesAsync(filePath, imageBytes);

            Console.WriteLine($"✓ QR kods veiksmīgi ģenerēts!");
            Console.WriteLine($"✓ Saglabāts: {fileName}");
            Console.WriteLine($"✓ Ceļš: {filePath}");
        }
    }
}
