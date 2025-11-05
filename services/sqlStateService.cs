namespace SqlStateGenerator.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using StateGenerator.Models;

public class StateSqlService
{
    public async Task GenerateStateInsertsAsync(string jsonFilePath, string outputSqlFilePath)
    {
        Console.WriteLine("Iniciando geração de script SQL para ESTADOS...");

        string jsonContent = await File.ReadAllTextAsync(jsonFilePath);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        List<Estado>? estados = JsonSerializer.Deserialize<List<Estado>>(jsonContent, options);

        if (estados == null || estados.Count == 0)
        {
            Console.WriteLine("Nenhum estado encontrado no JSON.");
            return;
        }

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("-- Script de inserção para states --");
        sqlBuilder.AppendLine();

        foreach (var estado in estados)
        {
            string safeNome = estado.Nome.Replace("'", "''");
            sqlBuilder.AppendFormat(
                "INSERT INTO states (id, nome, uf) VALUES ({0}, '{1}', '{2}');\n",
                estado.Id,
                safeNome,
                estado.Sigla
            );
        }

        await File.WriteAllTextAsync(outputSqlFilePath, sqlBuilder.ToString());

        Console.WriteLine($"Concluído! Arquivo salvo em: {outputSqlFilePath}");
    }
}
