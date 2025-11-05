namespace CitySqlGenerator.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GeradorSqlEstados.Models;

public class CitySqlService
{
    public async Task GenerateCityInsertsAsync(string jsonFilePath, string outputSqlFilePath)
    {
        Console.WriteLine("Iniciando geração de script SQL para CIDADES...");

        string jsonContent = await File.ReadAllTextAsync(jsonFilePath);

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        List<Cidade>? cidades = JsonSerializer.Deserialize<List<Cidade>>(jsonContent, options);

        if (cidades == null || cidades.Count == 0)
        {
            Console.WriteLine("Nenhuma cidade encontrada no JSON.");
            return;
        }

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine("-- Script de inserção para citys --");
        sqlBuilder.AppendLine();

        foreach (var cidade in cidades)
        {
            int cidadeId = cidade.Id;
            string safeNome = cidade.Nome.Replace("'", "''");
            int stateId = cidade.Estado.Id;

            sqlBuilder.AppendFormat(
                "INSERT INTO citys (id, nome, state_id) VALUES ({0}, '{1}', {2});\n",
                cidadeId,
                safeNome,
                stateId
            );
        }
        await File.WriteAllTextAsync(outputSqlFilePath, sqlBuilder.ToString());
        Console.WriteLine($"Concluído! Arquivo salvo em: {outputSqlFilePath}");
    }
}
