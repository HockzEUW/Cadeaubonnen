# CadeaubonnenProject

CadeaubonnenProject is een WPF-applicatie ontwikkeld als examenopdracht met oog op het combineren van verschillende technologieën in één project. 

Deze applicatie biedt gebruikers de mogelijkheid om digitale cadeaubonnen te kopen en te beheren.


## Functionaliteiten

- **Registratie en login:** gebruikers kunnen zich registreren en veilig inloggen
- **Cadeaubon kopen:** een bedrag en een thema kiezen, betalen via Stripe, en een unieke cadeauboncode via mail ontvangen
- **Cadeaubon verzenden:** na aankoop wordt de cadeaubon per e-mail verstuurd, inclusief een PDF-bijlage
- **Historiek:** overzicht tonen van alle gekochte cadeaubonnen en bijbehorende transacties
- **Wachtwoord vergeten:** verificatiecode via email versturen om het wachtwoord te resetten


## Technologieën

- **.NET 9**
- **WPF** voor de GUI
- **MailKit** en **MimeKit** voor het verzenden van mails
- **PdfSharpCore** voor het genereren van de PDF bijlagen
- **SQL Server** voor opslag
- **Stripe** integratie voor betalingen
- **xUnit** voor testing


## Projectstructuur

- **CadeaubonnenProject.Presentatie.Gebruiker.GUI**  
  WPF applicatie voor eindgebruikers
- **CadeaubonnenProject.Domein**  
  Businesslogica, DTO's, services zoals email en PDF
- **CadeaubonnenProject.Persistentie**  
  Data-accesslaag, repositories voor gebruikers, adressen, cadeaubonnen en transacties
- **CadeaubonnenProject.Tests**  
  Tests voor alle modellen
