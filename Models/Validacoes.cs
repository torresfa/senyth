using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace senyth.Models;

// Valores vazios passam: a obrigatoriedade é responsabilidade de [Required].
public sealed class CpfAttribute() : ValidationAttribute("Informe um CPF válido.")
{
    public override bool IsValid(object value)
    {
        if (value is not string texto || string.IsNullOrWhiteSpace(texto)) return true;
        var cpf = Normalizar(texto);
        return cpf.Length == 11 && cpf.All(char.IsAsciiDigit) && cpf.Distinct().Count() > 1
            && Digito(cpf, 9) == cpf[9] - '0' && Digito(cpf, 10) == cpf[10] - '0';
    }

    public static string Normalizar(string cpf) => Regex.Replace(cpf, @"[.\-/\s]", "");

    private static int Digito(string cpf, int quantidade)
    {
        var resto = Enumerable.Range(0, quantidade).Sum(i => (cpf[i] - '0') * (quantidade + 1 - i)) * 10 % 11;
        return resto == 10 ? 0 : resto;
    }
}

public sealed class CelularAttribute() : ValidationAttribute("Informe um celular com DDD (10 ou 11 dígitos).")
{
    public override bool IsValid(object value) =>
        value is not string texto || string.IsNullOrWhiteSpace(texto)
        || Regex.IsMatch(Regex.Replace(texto, @"[().\-+\s]", ""), @"\A[0-9]{10,11}\z");
}
