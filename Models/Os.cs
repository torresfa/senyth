using System.ComponentModel.DataAnnotations.Schema;

namespace senyth.Models;

public class Os
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public string Relato { get; set; }
    public int IdServico { get; set; }
    [NotMapped]
    public List<int> IdsServicos { get; set; } = [];
    public int Prazo { get; set; }
    public string Status { get; set; } = "Aberto";
    public string UsuarioFinalizacao { get; set; }
    public DateTime? DataFinalizacao { get; set; }
    public DateTime? EmailFinalizacaoEnviadoEm { get; set; }
    public string EmailFinalizacaoErro { get; set; }
    public List<OsImagem> Imagens { get; set; } = [];
    public List<OsServico> Servicos { get; set; } = [];
}
