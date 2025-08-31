using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Domein.Factories;

internal static class CadeaubonMapper
{
    public static Cadeaubon ConvertToCadeaubon(CadeaubonDto cadeaubonDto)
    {
        return new Cadeaubon(
            cadeaubonDto.Id,
            cadeaubonDto.UniekeCode,
            cadeaubonDto.Aankoopwaarde,
            cadeaubonDto.Aankoopdatum,
            cadeaubonDto.Thema,
            cadeaubonDto.Saldo);
    }

    public static CadeaubonDto ConvertToCadeaubonDto(Cadeaubon cadeaubon) {
        return new CadeaubonDto(cadeaubon.Id, cadeaubon.UniekeCode, cadeaubon.AankoopWaarde, cadeaubon.Aankoopdatum, cadeaubon.Vervaldatum, cadeaubon.Thema, cadeaubon.Saldo);
    }
}
