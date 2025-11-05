using System;
using System.IO;
using System.Threading.Tasks;
using CitySqlGenerator.Services;
using SqlStateGenerator.Services; // Importa todos os nossos serviços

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

            await stateService.GenerateStateInsertsAsync(stateJsonInput, stateSqlOutput);
            Console.WriteLine("---------------------------------");

            Console.WriteLine("\n--- Iniciando Job [Cidades] ---");
            var cityService = new CitySqlService();

            string cityJsonInput = Path.Combine(inputDirectory, "response-city.json");
            string citySqlOutput = Path.Combine(outputDirectory, "inserts_cidades.sql");

            await cityService.GenerateCityInsertsAsync(cityJsonInput, citySqlOutput);
            Console.WriteLine("---------------------------------");

            Console.WriteLine("\nAmbos os scripts foram gerados com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n--- OCORREU UM ERRO GERAL ---");
            Console.WriteLine(ex.Message);
        }
    }
}
