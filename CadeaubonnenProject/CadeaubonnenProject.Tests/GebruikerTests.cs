using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Tests;

public class GebruikerTests
{
    private static DateTime GeldigeGeboortedatum => DateTime.Today.AddYears(-18); // veronderstelde minimumleeftijd

    [Fact]
    public void Constructor_ValidParameters_ShouldCreateGebruiker()
    {
        var gebruiker = new Gebruiker(1, "Jansen", "Jan", GeldigeGeboortedatum, "jan.jansen@example.com", "Sterk1234", EGeslacht.M);

        Assert.Equal(1, gebruiker.Id);
        Assert.Equal("Jansen", gebruiker.Naam);
        Assert.Equal("Jan", gebruiker.Voornaam);
        Assert.Equal("jan.jansen@example.com", gebruiker.Emailadres);
        Assert.NotNull(gebruiker.Wachtwoord);
        Assert.Equal(EGeslacht.M, gebruiker.Geslacht);
        Assert.Empty(gebruiker.Cadeaubonnen);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidNaam_ShouldThrowArgumentException(string invalidNaam)
    {
        Assert.Throws<ArgumentException>(() =>
            new Gebruiker(1, invalidNaam, "Jan", GeldigeGeboortedatum, "jan.jansen@example.com", "Sterk1234", EGeslacht.M));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidVoornaam_ShouldThrowArgumentException(string invalidVoornaam)
    {
        Assert.Throws<ArgumentException>(() =>
            new Gebruiker(1, "Jansen", invalidVoornaam, GeldigeGeboortedatum, "jan.jansen@example.com", "Sterk1234", EGeslacht.M));
    }

    [Theory]
    [InlineData("foo")]
    [InlineData("foo@")]
    [InlineData("foo@bar")]
    [InlineData("foo@bar.")]
    [InlineData("@bar.com")]
    [InlineData("foo@.com")]
    public void Constructor_InvalidEmailadres_ShouldThrowArgumentException(string invalidEmail)
    {
        Assert.Throws<ArgumentException>(() =>
            new Gebruiker(1, "Jansen", "Jan", GeldigeGeboortedatum, invalidEmail, "Sterk1234", EGeslacht.M));
    }

    [Theory]
    [InlineData("zwak")]              // te kort, geen hoofdletter, geen cijfer
    [InlineData("geenCijferHier")]    // geen cijfer
    [InlineData("12345678")]          // geen hoofdletter, geen letter
    [InlineData("geenhoofdletter1")]  // geen hoofdletter
    [InlineData("SHORT1")]            // minder dan 8 tekens
    public void Constructor_InvalidWachtwoord_ShouldThrowArgumentException(string invalidWachtwoord)
    {
        Assert.Throws<ArgumentException>(() =>
            new Gebruiker(1, "Jansen", "Jan", GeldigeGeboortedatum, "jan.jansen@example.com", invalidWachtwoord, EGeslacht.M));
    }

    [Fact]
    public void Cadeaubonnen_ShouldBeEmptyOnCreation()
    {
        var gebruiker = new Gebruiker(1, "Jansen", "Jan", GeldigeGeboortedatum, "jan.jansen@example.com", "Sterk1234", EGeslacht.M);
        Assert.Empty(gebruiker.Cadeaubonnen);
    }

    [Fact]
    public void ToString_ShouldReturnCorrectFormat()
    {
        var gebruiker = new Gebruiker(2, "Jansen", "Jan", GeldigeGeboortedatum, "jan.jansen@example.com", "Sterk1234", EGeslacht.M);

        string result = gebruiker.ToString();

        Assert.Contains("Jan Jansen", result);
        Assert.Contains("jan.jansen@example.com", result);
        Assert.Contains("Geslacht: M", result);
        Assert.Contains("Aantal cadeaubonnen: 0", result);
    }
}