namespace GeradorSqlEstados.Models;

using System.Text.Json.Serialization;

public class EstadoResumido
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
}

public class Cidade
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("estado")]
    public EstadoResumido Estado { get; set; } = new EstadoResumido();
}
