using CadeaubonnenProject.Domein.DTOs;
using System.Windows;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI.Historiek
{
    public partial class CadeaubonInfoWindow : Window
    {
        public CadeaubonInfoWindow(CadeaubonDto cadeabonDto)
        {
            InitializeComponent();
            AankoopdatumText.Text = $"Aankoopdatum: {cadeabonDto.Aankoopdatum:dd/MM/yyyy}";
            ThemaText.Text = $"Thema: {cadeabonDto.Thema}";
            AankoopwaardeText.Text = $"Aankoopwaarde: {cadeabonDto.Aankoopwaarde} euro";
            UniekeCodeTextBox.Text = cadeabonDto.UniekeCode; 
            VervaldatumText.Text = $"Vervaldatum: {cadeabonDto.Vervaldatum:dd/MM/yyyy}";
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(UniekeCodeTextBox.Text);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}