using System.Text.Json.Serialization;

namespace senyth.Models;

public class OsImagem
{
    public int Id { get; set; }
    public int IdOs { get; set; }
    public string Url { get; set; } = string.Empty;
    // Nulo nas imagens antigas, cujo nome do arquivo está em Url.
    [JsonIgnore]
    public string NomeArquivo { get; set; }
    [JsonIgnore]
    public Os Os { get; set; } = null!;
}
