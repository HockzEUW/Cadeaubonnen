using System.Windows;
using System.Windows.Controls;
using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Registreren
{
    public partial class RegistrerenSchermIdentiteit : Window
    {
        private StartpaginaManager _startpaginaManager;
        private OverzichtManager _overzichtManager;

        public RegistrerenSchermIdentiteit(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            GeslachtComboBox.ItemsSource = Enum.GetValues(typeof(EGeslacht));
            GeboortedatumPicker.SelectedDate = DateTime.Today;
            GeboortedatumPicker.DisplayDateEnd = DateTime.Today;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                switch (textBox.Name)
                {
                    case "VoornaamTextBox":
                        VoornaamPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "AchternaamTextBox":
                        AchternaamPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "EmailTextBox":
                        EmailPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                }
            }
        }

        private void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }

        private void VolgendeButton_Click(object sender, RoutedEventArgs e)
        {
            try {
                string naam = AchternaamTextBox.Text;
                string voornaam = VoornaamTextBox.Text;
                
                if (GeboortedatumPicker.SelectedDate == null) {
                    throw new ArgumentException("Gelieve een geboortedatum op te geven");
                }
                DateTime geboortedatum = GeboortedatumPicker.SelectedDate.Value;

                string email = EmailTextBox.Text;
                string wachtwoord = WachtwoordPasswordBox.Password;

                EGeslacht geselecteerdGeslacht = EGeslacht.X;
                if (GeslachtComboBox.SelectedItem is EGeslacht geslacht) {
                    geselecteerdGeslacht = geslacht;
                }

                GebruikerDto gebruikerDto = new GebruikerDto(null, naam, voornaam, geboortedatum, email, wachtwoord, geselecteerdGeslacht, null);
                _startpaginaManager.ValideerGebruiker(gebruikerDto);
                RegistrerenSchermAdres scherm = new RegistrerenSchermAdres(
                    gebruikerDto,
                    _startpaginaManager,
                    _overzichtManager
                );
                scherm.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }            
        }

        private void GeslachtComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            GeslachtPlaceholder.Visibility = GeslachtComboBox.SelectedIndex == -1
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) {
            WachtwoordPlaceholder.Visibility = string.IsNullOrWhiteSpace(WachtwoordPasswordBox.Password) ? Visibility.Visible : Visibility.Hidden;
        }
    }
}
