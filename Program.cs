using System;
using System.IO;
using System.Threading.Tasks;
using GeradorSqlEstados.Services;

public class Program
{
    public static async Task Main(string[] args)
    {
        string inputDirectory = "files";
        string outputDirectory = "sql";

        Directory.CreateDirectory(outputDirectory);

        try
        {
            Console.WriteLine("--- Iniciando Job [Estados] ---");
            var stateService = new StateSqlService();

            string stateJsonInput = Path.Combine(inputDirectory, "response-state.json");
            string stateSqlOutput = Path.Combine(outputDirectory, "inserts_estados.sql");

            if (!File.Exists(stateJsonInput))
            {
                throw new FileNotFoundException(
                    $"[Estados] Arquivo não encontrado: {stateJsonInput}"
                );
            }

            await stateService.GenerateStateInsertsAsync(stateJsonInput, stateSqlOutput);
            Console.WriteLine("---------------------------------");

            Console.WriteLine("\n--- Iniciando Job [Cidades] ---");
            var cityService = new CitySqlService();

            string cityJsonInput = Path.Combine(inputDirectory, "response-city.json");
            string citySqlOutput = Path.Combine(outputDirectory, "inserts_cidades.sql");

            Console.WriteLine($"Verificando arquivo: {cityJsonInput}");
            if (!File.Exists(cityJsonInput))
            {
                throw new FileNotFoundException(
                    $"[Cidades] ARQUIVO NÃO ENCONTRADO: {cityJsonInput}"
                );
            }
            Console.WriteLine("Arquivo de Cidades encontrado. Processando...");

            await cityService.GenerateCityInsertsAsync(cityJsonInput, citySqlOutput);
            Console.WriteLine("---------------------------------");

            Console.WriteLine("\nAmbos os scripts foram gerados com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n--- OCORREU UM ERRO GERAL ---");
            Console.WriteLine(ex.Message);
            Console.WriteLine("\n--- Detalhes do Erro (StackTrace) ---");
            Console.WriteLine(ex.StackTrace);
        }
    }
}
