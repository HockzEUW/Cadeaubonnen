using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Models;

namespace CadeaubonnenProject.Domein.Factories;
internal static class TransactieMapper {
    public static Transactie ConvertToTransactie(TransactieDto transactieDto) {
        return new Transactie(
            transactieDto.PlaatsVanAankoop,
            transactieDto.GespendeerdeWaarde,
            transactieDto.TransactieDatum);
    }

    public static TransactieDto ConvertToTransactieDto(Transactie transactie) {
        return new TransactieDto(
            transactie.PlaatsVanAankoop,
            transactie.TransactieDatum,
            transactie.GespendeerdeWaarde);
    }
}
