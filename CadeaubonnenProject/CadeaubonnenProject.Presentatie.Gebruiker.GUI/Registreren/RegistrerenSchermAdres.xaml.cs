using System.Windows;
using System.Windows.Controls;
using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Registreren
{
    public partial class RegistrerenSchermAdres : Window
    {
        private StartpaginaManager _startpaginaManager;
        private OverzichtManager _overzichtManager;
        private GebruikerDto _gebruikerDto;

        public RegistrerenSchermAdres(GebruikerDto gebruikerDto, 
            StartpaginaManager startpaginaManager, OverzichtManager overzichtManager)
        {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
            _gebruikerDto = gebruikerDto;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                switch (textBox.Name)
                {
                    case "StraatnaamTextBox":
                        StraatnaamPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "HuisnummerTextBox":
                        HuisnummerPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "BusnummerTextBox":
                        BusnummerPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "GemeenteTextBox":
                        GemeentePlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "LandTextBox":
                        LandPlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                    case "PostcodeTextBox":
                        PostcodePlaceholder.Visibility = string.IsNullOrWhiteSpace(textBox.Text) ? Visibility.Visible : Visibility.Hidden;
                        break;
                }
            }
        }

        private void RegistrerenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (VoorwaardenCheckBox.IsChecked == true)
                {
                    AdresDto adresDto = new AdresDto(
                        StraatnaamTextBox.Text,
                        HuisnummerTextBox.Text,
                        BusnummerTextBox.Text,
                        PostcodeTextBox.Text,
                        GemeenteTextBox.Text,
                        LandTextBox.Text
                    );
                    _startpaginaManager.ValideerAdres(adresDto);

                    _startpaginaManager.RegistreerGebruiker(_gebruikerDto, adresDto);

                    MessageBox.Show("Account is succesvol geregistreerd!", "Succes", MessageBoxButton.OK);

                    InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
                    inlogScherm.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Je moet eerst de voorwaarden accepteren.");
                }
            }catch(Exception ex)
            {
                MessageBox.Show($"Er is een fout opgetreden: {ex.Message}", "Fout", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

        }

        private void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrerenSchermIdentiteit registrerenSchermIdentiteit = new RegistrerenSchermIdentiteit(_startpaginaManager, _overzichtManager);
            registrerenSchermIdentiteit.Show();
            Close();
        }
    }
}
