using System.Text.RegularExpressions;

namespace CadeaubonnenProject.Domein.Models;
internal class Gebruiker(int? id, string naam, string voornaam, DateTime geboortedatum, string emailadres, string wachtwoord, EGeslacht geslacht)
{
    public int? Id { get; } = id;
    public string Naam { get; } = IsValidNaam(naam);
    public string Voornaam { get; } = IsValidNaam(voornaam);
    public DateTime Geboortedatum { get; } = geboortedatum;
    public string Emailadres { get; } = IsValidEmail(emailadres);
    public string Wachtwoord { get; } = StartpaginaManager.HashWachtwoord(IsValidWachtwoord(wachtwoord));
    public EGeslacht Geslacht { get; } = geslacht;
    public Adres Adres { get; set; }
    public List<Cadeaubon> Cadeaubonnen { get; } = new();

    private static string IsValidNaam(string naam)
    {
        if (string.IsNullOrWhiteSpace(naam))
            throw new ArgumentException("Naam mag niet leeg zijn.");
        if (!Regex.IsMatch(naam, @"^[a-zA-ZÀ-ÿ\s\-]+$"))
            throw new ArgumentException("Naam bevat ongeldige tekens.");
        return naam.Trim();
    }
    private static string IsValidEmail(string email)
    {
        string patroon = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email, patroon))
            throw new ArgumentException("Ongeldig e-mailadres.");
        return email;
    }
    public static string IsValidWachtwoord(string wachtwoord) 
    {
        string patroon = @"^(?=.*[A-Z])(?=.*\d).{8,}$";

        if (!Regex.IsMatch(wachtwoord, patroon))
            throw new ArgumentException("Wachtwoord moet minstens 8 tekens bevatten, incl. een hoofdletter en een cijfer.");
        return wachtwoord;
    }
        
    public override string ToString()
    {
        return $"{Voornaam} {Naam} ({Emailadres}), " +
               $"Geslacht: {Geslacht}, Aantal cadeaubonnen: {Cadeaubonnen.Count}";
    }
}