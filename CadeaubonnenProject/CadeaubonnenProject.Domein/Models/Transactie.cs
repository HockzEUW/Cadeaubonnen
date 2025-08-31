namespace CadeaubonnenProject.Domein.Models;

internal class Transactie(string plaatsVanAankoop, double gespendeerdeWaarde, DateTime transactieDatum)
{
    public string PlaatsVanAankoop { get; } = IsValidPlaats(plaatsVanAankoop);
    public double GespendeerdeWaarde { get; } = IsValidBedrag(gespendeerdeWaarde);
    public DateTime TransactieDatum { get; } = IsValidDatum(transactieDatum);

    private static string IsValidPlaats(string plaats)
    {
        if (string.IsNullOrWhiteSpace(plaats))
            throw new ArgumentException("Plaats van aankoop mag niet leeg zijn.");
        return plaats.Trim();
    }
    private static double IsValidBedrag(double bedrag)
    {
        if (bedrag <= 0)
            throw new ArgumentException("Gespendeerde waarde moet positief zijn.");
        return bedrag;
    }
    private static DateTime IsValidDatum(DateTime datum)
    {
        if (datum > DateTime.Now)
            throw new ArgumentException("Transactiedatum kan niet in de toekomst liggen.");
        return datum;
    }
    public override string ToString()
    {
        return $"{PlaatsVanAankoop}: {GespendeerdeWaarde:C} op {TransactieDatum:d}";
    }
}