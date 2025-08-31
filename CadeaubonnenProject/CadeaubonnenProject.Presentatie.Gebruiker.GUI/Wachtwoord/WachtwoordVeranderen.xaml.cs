using System.Windows;
using System.Windows.Controls;
using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Wachtwoord;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen
{
    public partial class WachtwoordVeranderen : Window
    {
        private readonly StartpaginaManager _startpaginaManager;
        private readonly OverzichtManager _overzichtManager;
        private readonly GebruikerDto _gebruikerDto;
        private readonly int _verificatiecode;

        public WachtwoordVeranderen(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager, GebruikerDto gebruikerDto, int verificatiecode)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            _gebruikerDto = gebruikerDto;
            _verificatiecode = verificatiecode;
        }

        private void NewWWTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            NewWWPlaceholder.Visibility = string.IsNullOrWhiteSpace(NewWWTextBox.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        private void BevestigWWTextBox_TextChanged(object sender, RoutedEventArgs e)
        {
            BevestigWWPlaceholder.Visibility = string.IsNullOrWhiteSpace(BevestigWWTextBox.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        private void BevestigenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string newWachtwoord = NewWWTextBox.Text;
                string bevestigWachtwoord = BevestigWWTextBox.Text;
                if(string.IsNullOrWhiteSpace(newWachtwoord) || string.IsNullOrEmpty(bevestigWachtwoord))
                {
                    MessageBox.Show("Vul een nieuw wachtwoord in en bevestig deze.", "Invoervalidatie", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if(newWachtwoord == bevestigWachtwoord)
                {
                    _startpaginaManager.VeranderWachtwoord(_gebruikerDto.Emailadres, newWachtwoord);
                    MessageBox.Show("Wachtwoord is geupdate!", "Succes", MessageBoxButton.OK);

                    InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
                    inlogScherm.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show($"Het nieuw ingevulde wachtwoord moet hetzelfde zijn.", "Foutmelding", MessageBoxButton.OK, MessageBoxImage.Error);

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden tijdens het wachtwoord veranderen: \n{ex.Message}", "Foutmelding", MessageBoxButton.OK, MessageBoxImage.Error); 
            }
        }
        private void GaTerugButton_Click(object sender, RoutedEventArgs e)
        {
            WachtwoordVerificatiecode wachtwoordVerificatiecode = new WachtwoordVerificatiecode(_startpaginaManager, _overzichtManager, _gebruikerDto, _verificatiecode);
            wachtwoordVerificatiecode.Show();
            Close();
        }
    }
}
