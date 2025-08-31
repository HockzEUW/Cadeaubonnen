using System.Text.RegularExpressions;

namespace CadeaubonnenProject.Domein.Models;

internal class Adres(string straatnaam, string huisnummer, string? busnummer, string postcode, string gemeente, string landnaam)
{
    private static readonly Regex PostcodeRegex =
        new(@"^(\d{4,5}|\d{4} ?[A-Z]{2}|[A-Z]{1,2}\d[A-Z\d]? ?\d[A-Z]{2})$", RegexOptions.IgnoreCase);

    private static readonly Regex HuisnummerRegex =
        new(@"^\d+[a-zA-Z]{0,2}([-/]?\d*[a-zA-Z]?)?$");

    public string Straatnaam { get; } =
    string.IsNullOrWhiteSpace(straatnaam)
        ? throw new ArgumentNullException(nameof(straatnaam))
        : straatnaam.Trim();

    public string Huisnummer { get; } =
        IsValidHuisnummer(huisnummer);
    public string? Busnummer { get; } =
        busnummer;
    public string Postcode { get; } =
        IsValidPostcode(postcode);
    public string Gemeente { get; } =
    string.IsNullOrWhiteSpace(gemeente)
        ? throw new ArgumentNullException(nameof(gemeente))
        : gemeente.Trim();

    public string Landnaam { get; } =
        string.IsNullOrWhiteSpace(landnaam)
            ? throw new ArgumentNullException(nameof(landnaam))
            : landnaam.Trim();

    private static string IsValidPostcode(string postcode)
    {
        if (!PostcodeRegex.IsMatch(postcode))
            throw new ArgumentException($"Ongeldige postcode '{postcode}'. Ondersteunde formaten: 1000, 12345, 1234 AB, SW1A 1AA.");
        return postcode;
    }
    private static string IsValidHuisnummer(string huisnummer)
    {
        if (!HuisnummerRegex.IsMatch(huisnummer))
            throw new ArgumentException("Ongeldig huisnummer. Gebruik een getal, eventueel met letter (bijv. 12A).");
        return huisnummer;
    }
    public override string ToString()
    {
        return $"{Straatnaam} {Huisnummer}"
            + (string.IsNullOrEmpty(Busnummer)
            ? "" : $" Bus {Busnummer}") +
               $", {Postcode} {Gemeente}, {Landnaam}";
    }
}