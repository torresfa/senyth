namespace senyth.Models;

public class Os
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public string Relato { get; set; }
    public int IdServico { get; set; }
    public int Prazo { get; set; }
    public List<OsImagem> Imagens { get; set; } = [];
}
