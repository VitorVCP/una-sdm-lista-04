using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string url = "https://api.adviceslip.com/advice";

        HttpClient client = new HttpClient();

        string resposta = await client.GetStringAsync(url);

        JsonDocument json = JsonDocument.Parse(resposta);

        string conselho = json.RootElement
            .GetProperty("slip")
            .GetProperty("advice")
            .GetString();

        Console.WriteLine("Conselho de Hoje:");
        Console.WriteLine(conselho);
    }
}