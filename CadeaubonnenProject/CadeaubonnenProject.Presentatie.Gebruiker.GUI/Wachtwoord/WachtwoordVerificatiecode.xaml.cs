using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;
using System.Windows;
using System.Windows.Controls;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Wachtwoord
{
    public partial class WachtwoordVerificatiecode : Window
    {
        private readonly StartpaginaManager _startpaginaManager;
        private readonly OverzichtManager _overzichtManager;
        private readonly GebruikerDto _gebruikerDto;
        private readonly int _verificatiecode;

        public WachtwoordVerificatiecode(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager, GebruikerDto gebruikerDto, int verificatiecode)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            _gebruikerDto = gebruikerDto;
            _verificatiecode = verificatiecode;
        }

        private void VeriCodeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            VeriCodePlaceholder.Visibility = string.IsNullOrWhiteSpace(VeriCodeTextBox.Text) ? Visibility.Visible : Visibility.Hidden;
        }


        private void BevestigVerificatiecodeButton_Click(object sender, RoutedEventArgs e)
        {
            string ingevoerdeCode = VeriCodeTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(ingevoerdeCode))
            {
                MessageBox.Show("Vul de verificatiecode in.", "Invoervalidatie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (ingevoerdeCode != _verificatiecode.ToString())
            {
                MessageBox.Show("De ingevoerde verificatiecode is ongeldig.", "Invoervalidatie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            } else { 
                WachtwoordVeranderen wachtwoordVeranderen = new WachtwoordVeranderen(_startpaginaManager, _overzichtManager, _gebruikerDto, _verificatiecode);
            wachtwoordVeranderen.Show();
            Close();
            }
        }
        private void GaTerugButton_Click(object sender, RoutedEventArgs e)
        {
            WachtwoordEmail wachtwoordEmail = new WachtwoordEmail(_startpaginaManager, _overzichtManager);
            wachtwoordEmail.Show();
            Close();
        }
    }
}
