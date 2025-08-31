namespace CadeaubonnenProject.Domein.Models;

internal class Cadeaubon(int? id, string uniekeCode, int aankoopWaarde, DateTime aankoopDatum, EThema thema, double? saldo)
{
    public int? Id { get; } = id;
    public string UniekeCode { get; } = uniekeCode;
    public int AankoopWaarde { get; } = aankoopWaarde <= 0 ? throw new ArgumentException("Aankoopwaarde moet positief zijn.") : aankoopWaarde;
    public DateTime Aankoopdatum { get; } = aankoopDatum;
    public DateTime Vervaldatum { get; } = aankoopDatum.AddYears(1);
    public EThema Thema { get; } = thema;
    public double? Saldo { get; set; } = saldo;

    public override string ToString()
    {
        return $"Cadeaubon #{UniekeCode}: {Thema}, Waarde: {AankoopWaarde:C}";
    }
}