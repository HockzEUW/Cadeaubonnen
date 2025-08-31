using CadeaubonnenProject.Domein.DTOs;

namespace CadeaubonnenProject.Domein.Interfaces;

public interface IAdresReposistory
{
    // Andere CRUD operaties zijn niet nodig, anders kunnen deze hier makkelijk toegevoegd worden (Extension)

    int Add(AdresDto adresDto);
}
