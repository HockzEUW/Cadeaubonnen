namespace CadeaubonnenProject.Domein.DTOs;

public record GebruikerDto(
    int? Id,
    string Naam, 
    string Voornaam, 
    DateTime Geboortedatum,
    string Emailadres, 
    string Wachtwoord, 
    EGeslacht Geslacht,
    AdresDto? Adres);
