namespace CadeaubonnenProject.Domein.DTOs;

public record TransactieDto(
    string PlaatsVanAankoop,
    DateTime TransactieDatum, 
    double GespendeerdeWaarde
);
