using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Domein.Factories;

internal static class AdresMapper
{
    public static Adres ConvertToAdres(AdresDto adresDto)
    {
        return new Adres(
            adresDto.Straatnaam,
            adresDto.Huisnummer,
            adresDto.Busnummer,
            adresDto.Postcode,
            adresDto.Gemeente,
            adresDto.Landnaam);
    }

    public static AdresDto ConvertToAdresDto(Adres adres) {
        return new AdresDto(adres.Straatnaam, adres.Huisnummer, adres.Busnummer, adres.Postcode, adres.Gemeente, adres.Landnaam);
    }
}
