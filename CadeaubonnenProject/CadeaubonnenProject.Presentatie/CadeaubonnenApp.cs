using CadeaubonnenProject.Domein.Interfaces;

namespace CadeaubonnenProject.Presentatie;

public class CadeaubonnenApp
{
    public void Run()
    {
        IGebruikerRepository gebruikerRepository = new GebruikerRepositoryDb();
    }
}
