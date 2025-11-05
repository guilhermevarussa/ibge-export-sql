namespace GeradorSqlEstados.Services;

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
        sqlBuilder.AppendLine("-- Script de inserção para crecido.citys --");
        sqlBuilder.AppendLine();

        int cidadesPuladas = 0;

        foreach (var cidade in cidades)
        {
            int cidadeId = cidade.Id;
            string safeNome = cidade.Nome.Replace("'", "''");

            // Navegação segura que já fizemos
            int stateId = cidade.MicroRegiao?.MesoRegiao?.UF?.Id ?? 0;

            // --- ESTA É A NOVA VERIFICAÇÃO ---
            // Se o stateId for 0 (inválido), avise e pule este loop
            if (stateId == 0)
            {
                Console.WriteLine(
                    $"Aviso: PULANDO cidade '{safeNome}' (ID: {cidadeId}) por não ter um stateId válido."
                );
                cidadesPuladas++;
                continue; // 'continue' pula para a próxima cidade
            }
            // ---------------------------------

            // Se o stateId for válido, o código continua e adiciona o INSERT
            sqlBuilder.AppendFormat(
                "INSERT INTO crecido.citys (id, nome, stateId) VALUES ({0}, '{1}', {2});\n",
                cidadeId,
                safeNome,
                stateId
            );
        }

        await File.WriteAllTextAsync(outputSqlFilePath, sqlBuilder.ToString());

        Console.WriteLine($"Concluído! Arquivo salvo em: {outputSqlFilePath}");
        if (cidadesPuladas > 0)
        {
            Console.WriteLine(
                $"Total de {cidadesPuladas} cidades foram puladas por dados inconsistentes."
            );
        }
    }
}
