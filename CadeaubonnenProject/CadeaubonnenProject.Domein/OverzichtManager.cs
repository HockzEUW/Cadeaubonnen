using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Factories;
using CadeaubonnenProject.Domein.Interfaces;
using CadeaubonnenProject.Domein.Models;
using CadeaubonnenProject.Domein.Services;

namespace CadeaubonnenProject.Domein;

public class OverzichtManager(ICadeaubonRepository cadeaubonRepo, ITransactieRepository transactieRepo)
{
    private ICadeaubonRepository _cadeaubonRepository = cadeaubonRepo;
    private ITransactieRepository _transactieRepository = transactieRepo;
    private SerialNumberService _serialNumberService = new();

    public string KoopCadeaubon(CadeaubonDto cadeaubonDto, GebruikerDto gebruikerDto)
    {
        Cadeaubon cadeaubon = CadeaubonMapper.ConvertToCadeaubon(cadeaubonDto); // controle van domeinregels

        string betalingsReferentie = VerwerkBetaling(cadeaubonDto, gebruikerDto); 
        int cadeaubonId = _cadeaubonRepository.Add(cadeaubonDto, gebruikerDto.Id.Value);
        Cadeaubon cadeaubonMetId = new (cadeaubonId, cadeaubon.UniekeCode, cadeaubon.AankoopWaarde, cadeaubon.Aankoopdatum, cadeaubon.Thema, null);
        CadeaubonDto cadeaubonMetIdDto = CadeaubonMapper.ConvertToCadeaubonDto(cadeaubonMetId);
        foreach(var transactie in MaakRandomTransacties(cadeaubonDto)) {
            VoegTransactieToe(transactie, cadeaubonMetIdDto);
        };
        return betalingsReferentie;
    }

    public string GenereerUniekeCode() { 
        return _serialNumberService.CreateLicense();
    }

    public bool IsGeldigeUniekeCode(string code) { 
        return _serialNumberService.ValidateLicense(code);
    }

    public IEnumerable<CadeaubonDto> GeefAlleCadeaubonnen(int gebruikersId) {
        List<Cadeaubon> cadeaubonnen = new();
        var cadeaubonDtos = _cadeaubonRepository.GetAll(gebruikersId).ToList();
       
        foreach (CadeaubonDto cadeaubonDto in cadeaubonDtos)
        {
            var cadeaubon = CadeaubonMapper.ConvertToCadeaubon(cadeaubonDto);
            cadeaubon.Saldo = BerekenSaldo(cadeaubonDto);
            cadeaubonnen.Add(cadeaubon);
        }
        cadeaubonDtos.Clear();

        foreach (Cadeaubon cadeaubon in cadeaubonnen)
        {
            cadeaubonDtos.Add(CadeaubonMapper.ConvertToCadeaubonDto(cadeaubon));
        }
        return cadeaubonDtos;
    }

    public string VerwerkBetaling(CadeaubonDto cadeaubonDto, GebruikerDto gebruikerDto) {
        return PaymentService.ProcessPayment(Convert.ToDecimal(cadeaubonDto.Aankoopwaarde), gebruikerDto);
    }

    public IEnumerable<TransactieDto> MaakRandomTransacties(CadeaubonDto cadeaubonDto) {
        List<TransactieDto> randomTransacties = new();
        string[] plaatsen = { "Bol.com", "Coolblue", "Mediamarkt", "Hema", "Bijenkorf" };
        Random random = new();

        // Start met het volledige aankoopbedrag als saldo
        double resterendSaldo = cadeaubonDto.Aankoopwaarde;

        for (int i = 0; i < 3; i++) {
            if (resterendSaldo <= 0)
                break;

            // Genereer een willekeurig bedrag tussen 1 en resterendSaldo (afronden op 2 decimalen)
            double max = resterendSaldo;
            double bedrag = Math.Round((random.NextDouble() * (max - 1) + 1), 2);

            // Controleer of het bedrag niet groter is dan het resterende saldo
            if (bedrag > resterendSaldo)
                bedrag = resterendSaldo;

            string plaats = plaatsen[random.Next(plaatsen.Length)];

            TransactieDto randomTransactie = new(plaats, DateTime.Now.AddDays(-random.Next(0, 365)), bedrag);

            randomTransacties.Add(randomTransactie);

            resterendSaldo -= bedrag;
        }

        return randomTransacties;
    }

    public void VoegTransactieToe(TransactieDto transactieDto, CadeaubonDto cadeaubonDto) {
        _transactieRepository.Add(transactieDto, cadeaubonDto);
    }

    public IEnumerable<TransactieDto> GeefAlleTransacties(CadeaubonDto cadeaubonDto) {
        return _transactieRepository.GetAll(cadeaubonDto);
    }

    public double BerekenSaldo(CadeaubonDto cadeaubonDto)
    {
        double saldo = cadeaubonDto.Aankoopwaarde;
        List<TransactieDto> transacties = _transactieRepository.GetAll(cadeaubonDto).ToList(); 

        foreach (TransactieDto transactie in transacties)
        {
            saldo -= transactie.GespendeerdeWaarde;
        }
        return saldo;
    }
}
