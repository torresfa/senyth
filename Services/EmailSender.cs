using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace senyth.Services;

public interface IEmailSender
{
    Task EnviarAsync(EmailFinalizacao email, CancellationToken cancellationToken = default);
}

public sealed class SmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = "Senyth";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class SmtpEmailSender(IOptions<SmtpOptions> options) : IEmailSender
{
    public async Task EnviarAsync(EmailFinalizacao email, CancellationToken cancellationToken = default)
    {
        var smtp = options.Value;
        if (string.IsNullOrWhiteSpace(smtp.Host) || string.IsNullOrWhiteSpace(smtp.FromAddress))
            throw new InvalidOperationException("O envio SMTP ainda não foi configurado.");
        if (!MailAddress.TryCreate(email.Destinatario, out var destinatario))
            throw new InvalidOperationException("O cliente não possui um e-mail válido.");
        if (!MailAddress.TryCreate(smtp.FromAddress, out var remetente))
            throw new InvalidOperationException("O endereço do remetente SMTP é inválido.");

        using var mensagem = new MailMessage
        {
            From = new MailAddress(remetente.Address, smtp.FromName, Encoding.UTF8),
            Subject = email.Assunto,
            SubjectEncoding = Encoding.UTF8,
            Body = email.Html,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = true
        };
        mensagem.To.Add(destinatario);
        if (!string.IsNullOrEmpty(email.NomeAnexo))
            mensagem.Attachments.Add(new Attachment(
                new MemoryStream(Encoding.UTF8.GetBytes(email.Html)),
                email.NomeAnexo,
                "text/html"));

        using var cliente = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false
        };
        if (!string.IsNullOrWhiteSpace(smtp.Username))
            cliente.Credentials = new NetworkCredential(smtp.Username, smtp.Password);
        await cliente.SendMailAsync(mensagem, cancellationToken);
    }
}
