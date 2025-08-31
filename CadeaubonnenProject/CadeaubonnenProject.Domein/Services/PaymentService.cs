using CadeaubonnenProject.Domein.DTOs;
using Stripe;

namespace CadeaubonnenProject.Domein.Services; 
internal class PaymentService {
    public static string ProcessPayment(decimal amount, GebruikerDto gebruikerDto)
    {
        StripeClient client = new (""); //API key
        ChargeService x = new (client);
        Charge created = x.Create(new ChargeCreateOptions
        {
            Amount = (long)(amount * 100), // Stripe verwacht het bedrag in centen maar wij gebruiken euro dus x100
            Currency = "eur",
            Source = "tok_visa", // test token, in een echte applicatie zou je een echte token gebruiken
            Description = $"Betaling cadeaubon voor gebruiker {gebruikerDto.Id}."
        });
        return created.Id;
    }
}
