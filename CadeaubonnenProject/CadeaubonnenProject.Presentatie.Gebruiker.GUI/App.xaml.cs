using CadeaubonnenProject.Domein;
using CadeaubonnenProject.Domein.Interfaces;
using CadeaubonnenProject.Persistentie;
using CadeaubonnenProject.Presentatie.Gebruiker.GUI.Inloggen;
using System.Windows;

namespace CadeaubonnenProject.Presentatie.Gebruiker.GUI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e) {
        const string connectionString =
       // connectiestring
        IGebruikerRepository gebruikerRepo = new GebruikerRepositoryDb(connectionString);
        IAdresReposistory adresRepo = new AdresRepositoryDb(connectionString);
        ICadeaubonRepository cadeaubonRepo = new CadeaubonRepositoryDb(connectionString);
        ITransactieRepository transactieRepo = new TransactieRepositoryDb(connectionString);

        StartpaginaManager startpaginaManager = new StartpaginaManager(gebruikerRepo, adresRepo);
        OverzichtManager overzichtManager = new OverzichtManager(cadeaubonRepo, transactieRepo);

        InlogScherm app = new(startpaginaManager, overzichtManager);
        app.Show();
    }

    private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(e.Exception.Message);
        e.Handled = true;
    }
}
