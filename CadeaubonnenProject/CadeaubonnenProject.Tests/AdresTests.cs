using System;
using Xunit;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Tests;

public class AdresTests
{
    [Fact]
    public void Constructor_ValidParameters_ShouldCreateAdres()
    {
        // Arrange
        string straatnaam = "Kerkstraat";
        string huisnummer = "12A";
        string? busnummer = "3";
        string postcode = "1000";
        string gemeente = "Brussel";
        string landnaam = "België";

        // Act
        var adres = new Adres(straatnaam, huisnummer, busnummer, postcode, gemeente, landnaam);

        // Assert
        Assert.Equal(straatnaam, adres.Straatnaam);
        Assert.Equal(huisnummer, adres.Huisnummer);
        Assert.Equal(busnummer, adres.Busnummer);
        Assert.Equal(postcode, adres.Postcode);
        Assert.Equal(gemeente, adres.Gemeente);
        Assert.Equal(landnaam, adres.Landnaam);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidStraatnaam_ShouldThrowArgumentNullException(string straatnaam)
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Adres(straatnaam, "1", null, "1000", "Testgemeente", "Testland"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidGemeente_ShouldThrowArgumentNullException(string gemeente)
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Adres("Teststraat", "1", null, "1000", gemeente, "Testland"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidLandnaam_ShouldThrowArgumentNullException(string landnaam)
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Adres("Teststraat", "1", null, "1000", "Testgemeente", landnaam));
    }

    [Theory]
    [InlineData("!@#")]
    [InlineData("abcd")]
    [InlineData("12 34")]
    public void Constructor_InvalidPostcodes_ShouldThrowArgumentException(string invalidPostcode)
    {
        Assert.Throws<ArgumentException>(() =>
            new Adres("Teststraat", "1", null, invalidPostcode, "Testgemeente", "Testland"));
    }

    [Theory]
    [InlineData("12@")]
    [InlineData("abc")]
    [InlineData("12 3")]
    public void Constructor_InvalidHuisnummers_ShouldThrowArgumentException(string invalidHuisnummer)
    {
        Assert.Throws<ArgumentException>(() =>
            new Adres("Teststraat", invalidHuisnummer, null, "1000", "Testgemeente", "Testland"));
    }

    [Theory]
    [InlineData("1000")]
    [InlineData("12345")]
    [InlineData("1234 AB")]
    [InlineData("SW1A 1AA")]
    public void Constructor_ValidPostcodes_ShouldCreateAdres(string validPostcode)
    {
        var adres = new Adres("Teststraat", "1", null, validPostcode, "Testgemeente", "Testland");
        Assert.Equal(validPostcode, adres.Postcode);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("12A")]
    [InlineData("12-2")]
    [InlineData("12A/3")]
    [InlineData("12/3B")]
    public void Constructor_ValidHuisnummers_ShouldCreateAdres(string validHuisnummer)
    {
        var adres = new Adres("Teststraat", validHuisnummer, null, "1000", "Testgemeente", "Testland");
        Assert.Equal(validHuisnummer, adres.Huisnummer);
    }

    [Fact]
    public void ToString_WithBusnummer_ShouldReturnCorrectString()
    {
        var adres = new Adres("Kerkstraat", "12A", "3", "1000", "Brussel", "België");
        Assert.Equal("Kerkstraat 12A Bus 3, 1000 Brussel, België", adres.ToString());
    }

    [Fact]
    public void ToString_WithoutBusnummer_ShouldReturnCorrectString()
    {
        var adres = new Adres("Teststraat", "1", null, "1000", "Testgemeente", "Testland");
        Assert.Equal("Teststraat 1, 1000 Testgemeente, Testland", adres.ToString());
    }
}