using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.BeginScherm;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Registreren;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Wachtwoord;
using System.Windows;
using System.Windows.Controls;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen
{
    public partial class InlogScherm : Window
    {
        private readonly StartpaginaManager _startpaginaManager;
        private readonly OverzichtManager _overzichtManager;

        public InlogScherm(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MaakPlaceholderEmailLeeg();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e) {
            MaakPlaceholderPasswordLeeg();
            if (!wachtwoordZichtbaar)
                ZienbaarWachtwoordBox.Text = WachtwoordBox.Password;
        }

        private void MaakPlaceholderEmailLeeg()
        {
            EmailPlaceholder.Visibility = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? Visibility.Visible : Visibility.Hidden;
        }

        private void MaakPlaceholderPasswordLeeg()
        {
            PasswordPlaceholder.Visibility = string.IsNullOrWhiteSpace(WachtwoordBox.Password) ? Visibility.Visible : Visibility.Hidden;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string email = EmailTextBox.Text;
                string password = WachtwoordBox.Password;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Vul zowel een e-mailadres als een wachtwoord in.", "Invoervalidatie", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (_startpaginaManager.LogIn(email, password))
                {
                    BeginschermKiesBedrag beginschermKiesBedrag = new(_startpaginaManager, _overzichtManager, _startpaginaManager.GetGebruikerDtoByEmail(email));
                    beginschermKiesBedrag.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Inloggen mislukt. Controleer uw e-mailadres en wachtwoord.", "Foutmelding", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden tijdens het inloggen:\n{ex.Message}", "Foutmelding", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void WachtwoordVeranderenButton_Click(object sender, RoutedEventArgs e)
        {
            WachtwoordEmail wachtwoordVeranderenEmail = new(_startpaginaManager, _overzichtManager);
            wachtwoordVeranderenEmail.Show();
            Close();
        }
        private void RegistrerenButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrerenSchermIdentiteit registratieSchermIdentiteit = new(_startpaginaManager, _overzichtManager);
            registratieSchermIdentiteit.Show();
            Close();
        }

        private bool wachtwoordZichtbaar = false;

        private void WachtwoordZienbaarOfNietButton_Click(object sender, RoutedEventArgs e)
        {
            wachtwoordZichtbaar = !wachtwoordZichtbaar;

            if (wachtwoordZichtbaar)
            {
                ZienbaarWachtwoordBox.Text = WachtwoordBox.Password;
                WachtwoordBox.Visibility = Visibility.Collapsed;
                ZienbaarWachtwoordBox.Visibility = Visibility.Visible;
                NietZienbaarWachtwoordButton.Content = "🔒";
            }
            else
            {
                WachtwoordBox.Password = ZienbaarWachtwoordBox.Text;
                WachtwoordBox.Visibility = Visibility.Visible;
                ZienbaarWachtwoordBox.Visibility = Visibility.Collapsed;
                NietZienbaarWachtwoordButton.Content = "👁";
            }
        }

        private void ZienbaarWachtwoordBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            MaakPlaceholderPasswordLeeg();
            if (wachtwoordZichtbaar)
                WachtwoordBox.Password = ZienbaarWachtwoordBox.Text;
        }
    }
}
