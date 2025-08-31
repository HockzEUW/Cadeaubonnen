using System;
using Xunit;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Tests;

public class TransactieTests
{
    [Fact]
    public void Constructor_ValidParameters_ShouldCreateTransactie()
    {
        // Arrange
        string plaatsVanAankoop = "Winkel";
        double gespendeerdeWaarde = 20.0;
        DateTime transactieDatum = DateTime.Now;

        // Act
        var transactie = new Transactie(
            plaatsVanAankoop,
            gespendeerdeWaarde,
            transactieDatum);

        // Assert
        Assert.Equal(plaatsVanAankoop, transactie.PlaatsVanAankoop);
        Assert.Equal(gespendeerdeWaarde, transactie.GespendeerdeWaarde);
        Assert.Equal(transactieDatum, transactie.TransactieDatum);
    }
    [Fact]
    public void Constructor_InvalidTransactieDatum_ShouldThrowArgumentException()
    {
        // Arrange
        string plaatsVanAankoop = "Winkel";
        double gespendeerdeWaarde = 20.0;
        DateTime invalidTransactieDatum = DateTime.Now.AddDays(1);

        // Act & Assert
        Assert.Throws<ArgumentException>(()
            => new Transactie(
                plaatsVanAankoop,
                gespendeerdeWaarde,
                invalidTransactieDatum));
    }
    [Fact]
    public void ToString_ShouldReturnCorrectString()
    {
        // Arrange
        string plaatsVanAankoop = "Winkel";
        double gespendeerdeWaarde = 20.0;
        DateTime transactieDatum = DateTime.Now;
        var transactie = new Transactie(
            plaatsVanAankoop,
            gespendeerdeWaarde,
            transactieDatum);

        // Act
        string result = transactie.ToString();

        // Assert
        Assert.Equal($"{plaatsVanAankoop}: {gespendeerdeWaarde:C} " +
                     $"op {transactieDatum:d}", result);
    }

    [Theory]
    [InlineData("  Supermarkt  ", "Supermarkt")]
    [InlineData("\tWinkelstraat\n", "Winkelstraat")]
    public void Constructor_PlaatsVanAankoop_ShouldTrimWhitespace(string input, string expected)
    {
        // Arrange
        double gespendeerdeWaarde = 10.0;
        DateTime transactieDatum = DateTime.Now;

        // Act
        var transactie = new Transactie(input, gespendeerdeWaarde, transactieDatum);

        // Assert
        Assert.Equal(expected, transactie.PlaatsVanAankoop);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrNullPlaatsVanAankoop_ShouldThrowArgumentException(string invalidPlaats)
    {
        // Arrange
        double gespendeerdeWaarde = 5.0;
        DateTime transactieDatum = DateTime.Now;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Transactie(invalidPlaats, gespendeerdeWaarde, transactieDatum));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.5)]
    public void Constructor_NonPositiveGespendeerdeWaarde_ShouldThrowArgumentException(double invalidWaarde)
    {
        // Arrange
        string plaatsVanAankoop = "Winkel";
        DateTime transactieDatum = DateTime.Now;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Transactie(plaatsVanAankoop, invalidWaarde, transactieDatum));
    }

    [Fact]
    public void Constructor_TransactieDatumNow_ShouldBeAccepted()
    {
        // Arrange
        string plaatsVanAankoop = "Winkel";
        double gespendeerdeWaarde = 15.0;
        DateTime transactieDatum = DateTime.Now;

        // Act
        var transactie = new Transactie(plaatsVanAankoop, gespendeerdeWaarde, transactieDatum);

        // Assert
        Assert.Equal(transactieDatum, transactie.TransactieDatum);
    }
}