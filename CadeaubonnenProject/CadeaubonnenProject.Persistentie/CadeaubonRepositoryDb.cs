using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Interfaces;
using Microsoft.Data.SqlClient;

namespace CadeaubonnenProject.Persistentie;
public class CadeaubonRepositoryDb(string connectionString) : ICadeaubonRepository {
    public int Add(CadeaubonDto cadeaubonDto, int gebruikerId) {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        const string cadeaubonQuery = @"
            INSERT INTO Cadeaubonnen (UniekeCode, AankoopWaarde, Aankoopdatum, Thema, FK_GebruikersId)
            OUTPUT inserted.Id
            VALUES (@UniekeCode, @AankoopWaarde, @Aankoopdatum, @Thema, @FK_GebruikersId)";

        using var cadeaubonCommand = new SqlCommand(cadeaubonQuery, connection);
        cadeaubonCommand.Parameters.AddWithValue("@UniekeCode", cadeaubonDto.UniekeCode);
        cadeaubonCommand.Parameters.AddWithValue("@AankoopWaarde", cadeaubonDto.Aankoopwaarde);
        cadeaubonCommand.Parameters.AddWithValue("@Aankoopdatum", cadeaubonDto.Aankoopdatum);
        cadeaubonCommand.Parameters.AddWithValue("@Thema", cadeaubonDto.Thema);
        cadeaubonCommand.Parameters.AddWithValue("@FK_GebruikersId", gebruikerId);

        int cadeaubonId = (int)cadeaubonCommand.ExecuteScalar();

        return cadeaubonId;
    }

    public IEnumerable<CadeaubonDto> GetAll(int gebruikersId) {
        List<CadeaubonDto> cadeaubonnen = new();

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        const string cadeaubonQuery = @"
            SELECT Id, UniekeCode, AankoopWaarde, Aankoopdatum, Thema 
            FROM Cadeaubonnen
            WHERE FK_GebruikersId = @FK_GebruikersId";

        using var command = new SqlCommand(cadeaubonQuery, connection);
        command.Parameters.AddWithValue("@FK_GebruikersId", gebruikersId);
        using var reader = command.ExecuteReader();

        while (reader.Read()) {
            var cadeaubon = MapCadeaubonFromReader(reader);
            if (cadeaubon != null) {
                cadeaubonnen.Add(cadeaubon);
            }
        }
        return cadeaubonnen;
    }

    public CadeaubonDto GetById(int id) {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        const string cadeaubonQuery = @"
            SELECT Id, UniekeCode, AankoopWaarde, Aankoopdatum, Thema 
            FROM Cadeaubonnen
            WHERE Id = @Id";

        using var command = new SqlCommand(cadeaubonQuery, connection);
        command.Parameters.AddWithValue("@Id", id);
        using var reader = command.ExecuteReader();

        if (reader.Read()) {
            return MapCadeaubonFromReader(reader);
        } else {
            // Geen cadeaubon gevonden met dit id
            return null;
        }
    }

    private static CadeaubonDto? MapCadeaubonFromReader(SqlDataReader reader) {
        int id = reader.GetInt32(0);
        string uniekeCode = reader.GetString(1);
        int aankoopWaarde = reader.GetInt32(2);
        DateTime aankoopdatum = reader.GetDateTime(3);
        EThema thema = (EThema)Enum.Parse(typeof(EThema), reader.GetString(4));

        CadeaubonDto cadeaubonDto = new(
           id,
           uniekeCode,
           aankoopWaarde,
           aankoopdatum,
           null,
           thema,
           null);
        return cadeaubonDto;
    }
}
