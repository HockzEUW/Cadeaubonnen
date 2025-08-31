using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Interfaces;
using Microsoft.Data.SqlClient;

namespace CadeaubonnenProject.Persistentie;

public class GebruikerRepositoryDb : IGebruikerRepository {
    private readonly string _connectionString;

    public GebruikerRepositoryDb(string connectionString) {
        _connectionString = connectionString;
    }

    public void Add(GebruikerDto gebruikerDto, int adresId) {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string gebruikerQuery = @"
            INSERT INTO Gebruikers (Naam, Voornaam, Geboortedatum, Emailadres, Wachtwoord, Geslacht, FK_AdressenId)
            VALUES (@Naam, @Voornaam, @Geboortedatum, @Emailadres, @Wachtwoord, @Geslacht, @FK_AdressenId)";

        using var gebruikerCommand = new SqlCommand(gebruikerQuery, connection);
        gebruikerCommand.Parameters.AddWithValue("@Naam", gebruikerDto.Naam);
        gebruikerCommand.Parameters.AddWithValue("@Voornaam", gebruikerDto.Voornaam);
        gebruikerCommand.Parameters.AddWithValue("@Geboortedatum", gebruikerDto.Geboortedatum);
        gebruikerCommand.Parameters.AddWithValue("@Emailadres", gebruikerDto.Emailadres);
        gebruikerCommand.Parameters.AddWithValue("@Wachtwoord", gebruikerDto.Wachtwoord);
        gebruikerCommand.Parameters.AddWithValue("@Geslacht", gebruikerDto.Geslacht.ToString());
        gebruikerCommand.Parameters.AddWithValue("@FK_AdressenId", adresId);
        gebruikerCommand.ExecuteNonQuery();
    }

    public void UpdatePassword(string emailadres, string nieuwWachtwoord) {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string query = @"
            UPDATE Gebruikers
            SET Wachtwoord = @NieuwWachtwoord
            WHERE Emailadres = @Emailadres";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@NieuwWachtwoord", nieuwWachtwoord);
        command.Parameters.AddWithValue("@Emailadres", emailadres);
        command.ExecuteNonQuery();
    }

    public GebruikerDto GetByEmail(string email) {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string query = @"
            SELECT g.Id, g.Naam, g.Voornaam, g.Geboortedatum, g.Emailadres, g.Wachtwoord, g.Geslacht
            FROM Gebruikers g
            WHERE g.Emailadres = @Emailadres";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Emailadres", email);
        using var reader = command.ExecuteReader();

        if (reader.Read())
        {
            return MapGebruikerFromReader(reader);
        }
        else
        {
            // Geen gebruiker gevonden met dit e-mailadres
            return null;
        }
    }

    private static GebruikerDto? MapGebruikerFromReader(SqlDataReader reader) {
        int id = reader.GetInt32(0);
        string naam = reader.GetString(1);
        string voornaam = reader.GetString(2);
        DateTime geboortedatum = reader.GetDateTime(3);
        string emailadres = reader.GetString(4);
        string wachtwoord = reader.GetString(5);
        EGeslacht geslacht = (EGeslacht)Enum.Parse(typeof(EGeslacht), reader.GetString(6));

        GebruikerDto gebruikerDto = new(
           id,
           naam,
           voornaam,
           geboortedatum,
           emailadres,
           wachtwoord,
           geslacht,
           null);
        return gebruikerDto;
    }
}
