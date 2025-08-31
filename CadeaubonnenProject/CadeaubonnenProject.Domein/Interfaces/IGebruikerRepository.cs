using CadeaubonnenProject.Domein.DTOs;

namespace CadeaubonnenProject.Domein.Interfaces;

public interface IGebruikerRepository
{
    void Add(GebruikerDto gebruikerDto, int adresId);
    void UpdatePassword(string emailadres, string nieuwWachtwoord);
    GebruikerDto GetByEmail(string Email);
}
