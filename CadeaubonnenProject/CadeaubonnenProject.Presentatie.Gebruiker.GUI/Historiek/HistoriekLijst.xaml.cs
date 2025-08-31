using System.Windows;
using System.Windows.Controls;
using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.BeginScherm;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Historiek {
    /// <summary>
    /// Interaction logic for BeginschermKiesBedrag.xaml
    /// </summary>
    public partial class HistoriekLijst : Window {
        private readonly StartpaginaManager _startpaginaManager;
        private readonly OverzichtManager _overzichtManager;
        private readonly GebruikerDto _gebruikerDto;

        public HistoriekLijst(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager, GebruikerDto gebruikerDto) {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            _gebruikerDto = gebruikerDto;
            CadeaubonnenListView.ItemsSource = _overzichtManager.GeefAlleCadeaubonnen(gebruikerDto.Id.Value);
        }

        private void GaTerugButton_Click(object sender, RoutedEventArgs e) {
            BeginschermKiesBedrag beginschermKiesBedrag = new (_startpaginaManager, _overzichtManager, _gebruikerDto);
            beginschermKiesBedrag.Show();
            Close();
        }

        private void UitloggenButton_Click(object sender, RoutedEventArgs e) {
            InlogScherm inlogScherm = new (_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }

        private void CadeaubonnenListView_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            var geselecteerdeCadeaubon = CadeaubonnenListView.SelectedItem as CadeaubonDto;
            if (geselecteerdeCadeaubon == null) {
                TransactiesListView.ItemsSource = null;
                return;
            }
            TransactiesListView.ItemsSource = _overzichtManager.GeefAlleTransacties(geselecteerdeCadeaubon);
        }

        private void MeerInfoMenuItem_Click(object sender, RoutedEventArgs e) {
            var gekozenCadeaubon = CadeaubonnenListView.SelectedItem as CadeaubonDto;
            var infoWindow = new CadeaubonInfoWindow(gekozenCadeaubon) {
                Owner = this
            };
            infoWindow.ShowDialog();
        }
    }
}
