namespace senyth.Models;

public class OsImagem
{
    public int Id { get; set; }
    public int IdOs { get; set; }
    public string Url { get; set; } = string.Empty;
    public Os Os { get; set; } = null!;
}
