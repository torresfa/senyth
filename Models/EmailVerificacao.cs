namespace senyth.Models;

public class EmailVerificacao
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string CodigoHash { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public int Tentativas { get; set; }
}
