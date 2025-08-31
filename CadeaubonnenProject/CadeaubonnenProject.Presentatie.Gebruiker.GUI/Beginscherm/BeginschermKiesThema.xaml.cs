using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.DTOs;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.BeginScherm;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;
using System.Windows;
using System.Windows.Controls;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Beginscherm
{
    public partial class BeginschermKiesThema : Window
    {
        private StartpaginaManager _startpaginaManager;
        private OverzichtManager _overzichtManager;
        private GebruikerDto _gebruikerDto;
        private int _keuzeBedrag;

        public class ThemaKeuze
        {
            public EThema Thema { get; set; }
            public string AfbeeldingPad { get; set; }
        }

        public List<ThemaKeuze> ThemaOpties { get; set; }
        public EThema? GeselecteerdThema { get; set; }

        public BeginschermKiesThema(OverzichtManager overzichtManager, StartpaginaManager startpaginaManager, GebruikerDto gebruikerDto, int keuzeBedrag)
        {
            _overzichtManager = overzichtManager;
            _startpaginaManager = startpaginaManager;
            _gebruikerDto = gebruikerDto;
            _keuzeBedrag = keuzeBedrag;
            InitializeComponent();

            ThemaOpties = Enum.GetValues(typeof(EThema))
                          .Cast<EThema>()
                          .Select(t => new ThemaKeuze
                          {
                              Thema = t,
                              AfbeeldingPad = $"pack://application:,,,/CadeaubonnenProject.Presentatie.Gebruiker.GUI;component/Beginscherm/Thema{t}.png" // Zorg dat de bestandsnamen overeenkomen met enum-waarden
                          })
                          .ToList(); 

            DataContext = this;
        }

        public void VolgendeButton_Click(object sender, RoutedEventArgs e)
        {
            if (GeselecteerdThema == null)
            {
                MessageBox.Show("Gelieve een thema te kiezen.");
                return;
            }

            BeginschemStripe beginschermStripe = new BeginschemStripe(_gebruikerDto, _overzichtManager, _startpaginaManager, _keuzeBedrag, GeselecteerdThema.Value);
            beginschermStripe.Show();
            Close();
        }

        public void TerugButton_Click(object sender, RoutedEventArgs e)
        {
            BeginschermKiesBedrag beginschermKiesBedrag = new BeginschermKiesBedrag(_startpaginaManager, _overzichtManager, _gebruikerDto);
            beginschermKiesBedrag.Show();
            Close();
        }

        public void UitloggenButton_Click(object sender, RoutedEventArgs e)
        {
            InlogScherm inlogScherm = new InlogScherm(_startpaginaManager, _overzichtManager);
            inlogScherm.Show();
            Close();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.DataContext is ThemaKeuze keuze)
            {
                GeselecteerdThema = keuze.Thema;
            }
        }
    }
}
