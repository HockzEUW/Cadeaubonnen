
namespace CadeaubonnenProject.Domein.DTOs;

public record CadeaubonDto(
    int? Id,
    string UniekeCode, 
    int Aankoopwaarde, 
    DateTime Aankoopdatum,
    DateTime? Vervaldatum,
    EThema Thema,
    double? Saldo
);
