using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Interfaces;
using Microsoft.Data.SqlClient;

namespace CadeaubonnenProject.Persistentie;
public class TransactieRepositoryDb : ITransactieRepository {
    private readonly string _connectionString;
    public TransactieRepositoryDb(string connectionString) {
        _connectionString = connectionString;
    }

    public void Add(TransactieDto transactieDto, CadeaubonDto cadeaubonDto) {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string transactieQuery = @"
            INSERT INTO Transacties (PlaatsVanAankoop, TransactieDatum, GespendeerdeWaarde, FK_CadeaubonnenId)
            VALUES (@PlaatsVanAankoop, @TransactieDatum, @GespendeerdeWaarde, @FK_CadeaubonnenId)";

        using var transactieCommand = new SqlCommand(transactieQuery, connection);
        transactieCommand.Parameters.AddWithValue("@PlaatsVanAankoop", transactieDto.PlaatsVanAankoop);
        transactieCommand.Parameters.AddWithValue("@TransactieDatum", transactieDto.TransactieDatum);
        transactieCommand.Parameters.AddWithValue("@GespendeerdeWaarde", transactieDto.GespendeerdeWaarde);
        transactieCommand.Parameters.AddWithValue("@FK_CadeaubonnenId", cadeaubonDto.Id);
        transactieCommand.ExecuteNonQuery();
    }

    public IEnumerable<TransactieDto> GetAll(CadeaubonDto cadeaubonDto) {
        List<TransactieDto> transacties = new();

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string transactieQuery = @"
            SELECT PlaatsVanAankoop, TransactieDatum, GespendeerdeWaarde
            FROM Transacties
            WHERE FK_CadeaubonnenId = @FK_CadeaubonnenId";

        using var transactieCommand = new SqlCommand(transactieQuery, connection);
        transactieCommand.Parameters.AddWithValue("@FK_CadeaubonnenId", cadeaubonDto.Id);
        using var reader = transactieCommand.ExecuteReader();

        while (reader.Read()) {
            var transactie = MapTransactieFromReader(reader);
            if (transactie != null) {
                transacties.Add(transactie);
            }
        }
        return transacties;
    }

    private static TransactieDto? MapTransactieFromReader(SqlDataReader reader) {
        string plaatsVanAankoop = reader.GetString(0);
        DateTime transactieDatum = reader.GetDateTime(1);
        double gespendeerdeWaarde = Decimal.ToDouble(reader.GetDecimal(2));

        TransactieDto transactieDto = new(
           plaatsVanAankoop,
           transactieDatum,
           gespendeerdeWaarde);
        return transactieDto;
    }
}
