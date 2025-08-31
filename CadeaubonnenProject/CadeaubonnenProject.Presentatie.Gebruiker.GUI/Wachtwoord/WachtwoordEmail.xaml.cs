using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;
using CadeaubonnenProject.Domein.Services;
using System.Windows;
using System.Windows.Controls;


namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Wachtwoord {

    public partial class WachtwoordEmail : Window {
        private readonly StartpaginaManager _startpaginaManager;
        private readonly OverzichtManager _overzichtManager;

        public WachtwoordEmail(StartpaginaManager startpaginaManager, OverzichtManager overzichtManager) {
            InitializeComponent();
            _startpaginaManager = startpaginaManager;
            _overzichtManager = overzichtManager;
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e) {
            EmailPlaceholder.Visibility = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? Visibility.Visible : Visibility.Hidden;
        }


        private void VerstuurVerificatiecodeButton_Click(object sender, RoutedEventArgs e) {

            string email = EmailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email)) {
                MessageBox.Show("Vul een geldig e-mailadres in.");
                return;
            }

            // Controleer of het e-mailadres bestaat in de database
            var gebruikerDto = _startpaginaManager.GetGebruikerDtoByEmail(email);
            if (gebruikerDto == null) {
                MessageBox.Show("Dit e-mailadres is niet geregistreerd. Probeer het opnieuw of registreer een nieuw account.");
                return;
            } else {

                var random = new Random();
                int code = random.Next(100000, 999999);

                try {
                    EmailService.VerstuurVerificatieCode(gebruikerDto, code.ToString());

                    MessageBox.Show("Verificatiecode verzonden!");
                    var verificatieScherm = new WachtwoordVerificatiecode(_startpaginaManager, _overzichtManager, gebruikerDto, code);
                    verificatieScherm.Show();
                    Close();
                } catch (Exception ex) {
                    MessageBox.Show("Fout bij verzenden: " + ex.Message);
                }
            }
        }
        private void GaTerugButton_Click(object sender, RoutedEventArgs e) {
            InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }
    }
}
