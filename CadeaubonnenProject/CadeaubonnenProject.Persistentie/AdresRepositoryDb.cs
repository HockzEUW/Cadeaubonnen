using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Interfaces;
using Microsoft.Data.SqlClient;

namespace CadeaubonnenProject.Persistentie;

public class AdresRepositoryDb(string connectionString) : IAdresReposistory {
    public int Add(AdresDto adresDto) {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        const string adresQuery = @"
            INSERT INTO Adressen (Straatnaam, Huisnummer, Busnummer, Postcode, Gemeente, Land)
            OUTPUT inserted.Id
            VALUES (@Straatnaam, @Huisnummer, @Busnummer, @Postcode, @Gemeente, @Land)";

        using var adresCommand = new SqlCommand(adresQuery, connection);
        adresCommand.Parameters.AddWithValue("@Straatnaam", adresDto.Straatnaam);
        adresCommand.Parameters.AddWithValue("@Huisnummer", adresDto.Huisnummer);
        adresCommand.Parameters.AddWithValue("@Busnummer", adresDto.Busnummer);
        adresCommand.Parameters.AddWithValue("@Postcode", adresDto.Postcode);
        adresCommand.Parameters.AddWithValue("@Gemeente", adresDto.Gemeente);
        adresCommand.Parameters.AddWithValue("@Land", adresDto.Landnaam);

        int newAdresID = (int) adresCommand.ExecuteScalar();

        return newAdresID;
    }
}

