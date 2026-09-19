using System.Globalization;
using System.Text.Encodings.Web;
using senyth.Models;

namespace senyth.Services;

public sealed record EmailFinalizacao(
    string Destinatario,
    string Assunto,
    string Html,
    string NomeAnexo);

public static class OrdemFinalizadaEmail
{
    public static EmailFinalizacao Criar(Os os, Cliente cliente, Servico servico)
    {
        static string Encode(string value) => HtmlEncoder.Default.Encode(value);
        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        var finalizadaEm = os.DataFinalizacao?.ToUniversalTime().ToString("dd/MM/yyyy 'às' HH:mm 'UTC'", cultura) ?? "Não informada";
        var valor = servico.Valor.ToString("C", cultura);
        var html = $$"""
            <!doctype html>
            <html lang="pt-BR">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width,initial-scale=1">
              <title>Ordem de serviço #{{os.Id}}</title>
            </head>
            <body style="margin:0;background:#f6f3f8;color:#24152e;font-family:Arial,sans-serif">
              <main style="max-width:680px;margin:0 auto;padding:32px 20px">
                <section style="background:#fff;border:1px solid #e3dce8;border-radius:12px;overflow:hidden">
                  <header style="padding:24px 28px;background:#3c0561;color:#fff">
                    <p style="margin:0 0 6px;font-size:12px;letter-spacing:.14em">SENYTH · ORDEM DE SERVIÇO</p>
                    <h1 style="margin:0;font-size:26px">OS #{{os.Id:D6}} concluída</h1>
                  </header>
                  <div style="padding:28px">
                    <p>Olá, <strong>{{Encode(cliente.Nome ?? string.Empty)}}</strong>.</p>
                    <p>Seu atendimento foi concluído. Confira abaixo o resumo da ordem de serviço.</p>
                    <table style="width:100%;border-collapse:collapse;margin-top:22px">
                      <tr><td style="padding:9px 0;color:#6c5d75">Serviço</td><td style="padding:9px 0;text-align:right"><strong>{{Encode(servico.Nome ?? string.Empty)}}</strong></td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Descrição</td><td style="padding:9px 0;text-align:right">{{Encode(servico.Descricao ?? string.Empty)}}</td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Valor</td><td style="padding:9px 0;text-align:right">{{valor}}</td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Prazo</td><td style="padding:9px 0;text-align:right">{{os.Prazo}} dia(s)</td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Status</td><td style="padding:9px 0;text-align:right">{{Encode(os.Status ?? string.Empty)}}</td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Finalização</td><td style="padding:9px 0;text-align:right">{{finalizadaEm}}</td></tr>
                      <tr><td style="padding:9px 0;color:#6c5d75">Responsável</td><td style="padding:9px 0;text-align:right">{{Encode(os.UsuarioFinalizacao ?? string.Empty)}}</td></tr>
                    </table>
                    <div style="margin-top:22px;padding:16px;background:#f6f3f8;border-radius:8px">
                      <strong>Relato</strong>
                      <p style="margin:8px 0 0;white-space:pre-wrap">{{Encode(os.Relato ?? string.Empty)}}</p>
                    </div>
                  </div>
                </section>
              </main>
            </body>
            </html>
            """;

        return new EmailFinalizacao(
            cliente.Email?.Trim() ?? string.Empty,
            $"Senyth · OS #{os.Id} concluída",
            html,
            $"OS-{os.Id:D6}.html");
    }
}
