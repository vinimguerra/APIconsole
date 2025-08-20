using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

public class BankInfo
{
    public string ispb { get; set; }
    public string name { get; set; }
    public int code { get; set; }
    public string fullName { get; set; }
}

class Program
{
    static async Task Main(string[] args)
    {
        string continuar = string.Empty;
        do
        {
            Console.Clear();
            Console.WriteLine("---Consulta Bancária---");
            Console.Write("Digite o código do banco: ");

            string codigoBanco = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(codigoBanco))
            {
                Console.WriteLine("\nCódigo do banco não pode ser vazio. Tente novamente.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                continue;
            }
            string url = $"https://brasilapi.com.br/api/banks/v1/{codigoBanco}";

            using var client = new HttpClient();

            try
            {
                Console.WriteLine("\nConsultando informações do banco...");

                HttpResponseMessage response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("\nBanco não encontrado ou erro na consulta.");
                }
                else
                {
                    Console.WriteLine("Consulta realizada com sucesso!");

                    string responseBody = await response.Content.ReadAsStringAsync();

                    var option = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    BankInfo banco = JsonSerializer.Deserialize<BankInfo>(responseBody, option);

                    Console.WriteLine($"\nCódigo do Banco: {banco.code}");
                    Console.WriteLine($"Nome do Banco: {banco.name}");
                    Console.WriteLine($"Nome Completo do Banco: {banco.fullName}");
                    Console.WriteLine($"ISPB: {banco.ispb}");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("\nErro ao consultar o banco. Verifique o código e tente novamente.");
                Console.WriteLine($"Mensagem de erro: {e.Message}");
            }
            finally
            {
                Console.WriteLine("\nFim da consulta...");
            }

            Console.Write("\nDeseja continuar? (s/n): ");
            continuar = Console.ReadLine();
        } while (continuar?.Trim().ToUpper() == "S");

        Console.WriteLine("Obrigado por usar o sistema de consulta bancária!");
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}


