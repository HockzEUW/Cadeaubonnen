using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Domein.Factories;

internal static class GebruikerMapper
{
    public static Gebruiker ConvertToGebruiker(GebruikerDto gebruikerDto)
    {
        return new Gebruiker(
            gebruikerDto.Id,
            gebruikerDto.Naam, 
            gebruikerDto.Voornaam, 
            gebruikerDto.Geboortedatum,
            gebruikerDto.Emailadres,
            gebruikerDto.Wachtwoord, 
            gebruikerDto.Geslacht
            );
    }

    public static GebruikerDto ConvertToGebruikerDto(
    Gebruiker gebruiker, AdresDto adresDto) {
        return new GebruikerDto(
            gebruiker.Id,
            gebruiker.Naam,
            gebruiker.Voornaam,
            gebruiker.Geboortedatum,
            gebruiker.Emailadres,
            gebruiker.Wachtwoord,
            gebruiker.Geslacht,
            adresDto);
    }
}
