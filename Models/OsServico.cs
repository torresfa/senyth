using System.Text.Json.Serialization;

namespace senyth.Models;

public class OsServico
{
    public int IdOs { get; set; }
    public int IdServico { get; set; }

    [JsonIgnore]
    public Os Os { get; set; }
    public Servico Servico { get; set; }
}
