using System;
using Xunit;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Tests;

public class CadeaubonTests
{
    [Fact]
    public void Constructor_ValidParameters_ShouldCreateCadeaubon()
    {
        var bon = new Cadeaubon(1, "ABC123", 100, DateTime.Today, EThema.Verjaardag, 50.0);

        Assert.Equal(1, bon.Id);
        Assert.Equal("ABC123", bon.UniekeCode);
        Assert.Equal(100, bon.AankoopWaarde);
        Assert.Equal(DateTime.Today, bon.Aankoopdatum.Date);
        Assert.Equal(EThema.Verjaardag, bon.Thema);
        Assert.Equal(50.0, bon.Saldo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Constructor_InvalidAankoopWaarde_ShouldThrowArgumentException(int invalidWaarde)
    {
        Assert.Throws<ArgumentException>(() =>
            new Cadeaubon(1, "DEF456", invalidWaarde, DateTime.Now, EThema.Geboorte, 0.0));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_InvalidUniekeCode_ShouldStillSetProperty(string uniekeCode)
    {
        var bon = new Cadeaubon(1, uniekeCode, 100, DateTime.Today, EThema.Verjaardag, 50.0);
        Assert.Equal(uniekeCode, bon.UniekeCode);
    }

    [Fact]
    public void Constructor_NullSaldo_ShouldSetSaldoToNull()
    {
        var bon = new Cadeaubon(1, "NULLS", 100, DateTime.Today, EThema.Verjaardag, null);
        Assert.Null(bon.Saldo);
    }

    [Fact]
    public void Constructor_ShouldSetVervaldatum_OneYearAfterAankoopdatum()
    {
        DateTime aankoopDatum = new(2025, 6, 3);
        var bon = new Cadeaubon(1, "VERVAL", 100, aankoopDatum, EThema.Verjaardag, 50.0);

        Assert.Equal(aankoopDatum.AddYears(1), bon.Vervaldatum);
    }

    [Fact]
    public void ToString_ShouldContainExpectedInformation()
    {
        var bon = new Cadeaubon(2, "XYZ789", 200, DateTime.Today, EThema.MidwinterseFeesten, 150);

        string result = bon.ToString();

        Assert.Contains("Cadeaubon #XYZ789", result);
        Assert.Contains("MidwinterseFeesten", result);
        Assert.Contains("Waarde:", result);
    }
}