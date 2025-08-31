using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Domein.Services;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.BeginScherm;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;
using System.Windows;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Beginscherm
{
    public partial class BeginschemStripe : Window
    {
        private StartpaginaManager _startpaginaManager;
        private OverzichtManager _overzichtManager;
        private GebruikerDto _gebruikerDto;
        private CadeaubonDto _cadeaubonDto;
        private int _keuzeBedrag;
        private EThema _thema;

        public BeginschemStripe(GebruikerDto gebruikerDto, OverzichtManager overzichtManager, StartpaginaManager startpaginaManager, int keuzeBedrag, EThema thema)
        {
            _gebruikerDto = gebruikerDto;
            _overzichtManager = overzichtManager;
            _startpaginaManager = startpaginaManager;
            _keuzeBedrag = keuzeBedrag;
            _thema = thema;
            InitializeComponent();
        }

        public void VolgendeButton_Click(object sender, RoutedEventArgs e)
        {
            _cadeaubonDto = new(null, _overzichtManager.GenereerUniekeCode(), _keuzeBedrag, DateTime.Now, null, _thema, null);
            string betalingsReferentie = _overzichtManager.KoopCadeaubon(_cadeaubonDto, _gebruikerDto);
            MessageBox.Show($"Betaling {betalingsReferentie} is gelukt.", "Succes", MessageBoxButton.OK);

            EmailService.VerstuurCadeaubon(_gebruikerDto, _cadeaubonDto, betalingsReferentie);

            BeginschermKiesBedrag beginschermKiesBedrag = new BeginschermKiesBedrag(_startpaginaManager, _overzichtManager, _gebruikerDto);
            beginschermKiesBedrag.Show();
            Close();
        }

        public void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            BeginschermKiesThema beginschermKiesThema = new BeginschermKiesThema(_overzichtManager, _startpaginaManager, _gebruikerDto, _keuzeBedrag);
            beginschermKiesThema.Show();
            Close();
        }

        public void UitloggenButton_Click(object sender, RoutedEventArgs e)
        {
            InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }
    }
}