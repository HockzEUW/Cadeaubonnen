using CadeaubonnenProject.Domein.Interfaces;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Factories;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Domein
{
    public class StartpaginaManager(IGebruikerRepository gebruikerRepo, IAdresReposistory adresRepo) {
        private IGebruikerRepository _gebruikerRepository = gebruikerRepo;
        private IAdresReposistory _adresRepository = adresRepo;

        public string Verificatiecode { get; set; }

        public bool LogIn(string email, string ingegevenWachtwoord) {
            GebruikerDto gebruikerDto = _gebruikerRepository.GetByEmail(email);
            if (gebruikerDto == null) {
                return false;
            }
            return VerifieerWachtwoord(ingegevenWachtwoord, gebruikerDto.Wachtwoord);
        }

        public static bool VerifieerWachtwoord(string ingegevenWachtwoord, string opgeslagenWachtwoordHash) {
            return BCrypt.Net.BCrypt.Verify(ingegevenWachtwoord, opgeslagenWachtwoordHash);
        }

        public static string HashWachtwoord(string wachtwoord) {
            return BCrypt.Net.BCrypt.HashPassword(wachtwoord);
        }

        public void ValideerGebruiker(GebruikerDto gebruikerDto) {
            GebruikerMapper.ConvertToGebruiker(gebruikerDto);
        }

        public void ValideerAdres(AdresDto adresDto) {
            AdresMapper.ConvertToAdres(adresDto);
        }

        public void RegistreerGebruiker(GebruikerDto gebruikerDto, AdresDto adresDto) {
            // Wegschrijven naar de DB
            Gebruiker gebruiker = GebruikerMapper.ConvertToGebruiker(gebruikerDto);
            GebruikerDto gebruikerDtoGehashed = GebruikerMapper.ConvertToGebruikerDto(gebruiker, adresDto);
            int adresId = _adresRepository.Add(adresDto);
            _gebruikerRepository.Add(gebruikerDtoGehashed, adresId);
        }

        public GebruikerDto GetGebruikerDtoByEmail(string email) {
            return _gebruikerRepository.GetByEmail(email);
        }

        public void VeranderWachtwoord(string emailadres, string nieuwWachtwoord) {
            Gebruiker.IsValidWachtwoord(nieuwWachtwoord);
            _gebruikerRepository.UpdatePassword(emailadres, HashWachtwoord(nieuwWachtwoord));
        }
    }
}
