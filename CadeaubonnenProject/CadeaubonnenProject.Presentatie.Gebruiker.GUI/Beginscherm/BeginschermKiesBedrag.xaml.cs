using System.Windows;
using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Beginscherm;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Historiek;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.BeginScherm
{
    /// <summary>
    /// Interaction logic for BeginschermKiesBedrag.xaml
    /// </summary>
    public partial class BeginschermKiesBedrag : Window
    {
        private StartpaginaManager _startpaginaManager;
        private OverzichtManager _overzichtManager;
        private GebruikerDto _gebruikerDto;
        private int _keuzeBedrag;

        public BeginschermKiesBedrag(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager, GebruikerDto gebruikerDto)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            _gebruikerDto = gebruikerDto;
        }
        private void VolgendeButton_Click(object sender, RoutedEventArgs e)
        {
            if (Bedrag20.IsChecked == true)
            {
                _keuzeBedrag = 20;
            }
            else if (Bedrag50.IsChecked == true)
            {
                _keuzeBedrag = 50;
            }
            else if (EigenBedragRadio.IsChecked == true)
            {
                if (int.TryParse(EigenBedragTextBox.Text, out int eigenBedrag))
                {
                    if (eigenBedrag < 1)
                    {
                        MessageBox.Show("Gelieve een positief bedrag in te geven.");
                        return;
                    }

                    _keuzeBedrag = eigenBedrag;
                }
                else
                {
                    MessageBox.Show("Gelieve een geldig numeriek bedrag in te geven.");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Gelieve een bedrag te kiezen.");
                return;
            }

            BeginschermKiesThema beginschermKiesThema = new BeginschermKiesThema(_overzichtManager, _startpaginaManager, _gebruikerDto, _keuzeBedrag);
            beginschermKiesThema.Show();
            Close();
        }

        private void HistoriekButton_Click(object sender, RoutedEventArgs e)
        {
            HistoriekLijst historiekLijst = new HistoriekLijst(_startpaginaManager, _overzichtManager, _gebruikerDto);
            historiekLijst.Show();
            Close();
        }

        private void UitloggenButton_Click( object sender, RoutedEventArgs e)
        {
            InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }

        private void EigenBedragTextBox_GotFocus(object sender, RoutedEventArgs e) {
            EigenBedragRadio.IsChecked = true;
        }
    }
}
