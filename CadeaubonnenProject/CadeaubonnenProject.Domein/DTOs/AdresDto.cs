namespace CadeaubonnenProject.Domein.DTOs;

public record AdresDto(
    string Straatnaam, 
    string Huisnummer, 
    string? Busnummer, 
    string Postcode, 
    string Gemeente, 
    string Landnaam);