namespace GeradorSqlEstados.Models;

using System.Text.Json.Serialization;

public class UFResumida
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
}

public class MesoRegiao
{
    [JsonPropertyName("UF")]
    public UFResumida UF { get; set; } = new UFResumida();
}

public class MicroRegiao
{
    [JsonPropertyName("mesorregiao")]
    public MesoRegiao MesoRegiao { get; set; } = new MesoRegiao();
}

public class Cidade
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("microrregiao")]
    public MicroRegiao MicroRegiao { get; set; } = new MicroRegiao();
}
