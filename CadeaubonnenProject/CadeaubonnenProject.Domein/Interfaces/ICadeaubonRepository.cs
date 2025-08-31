using CadeaubonnenProject.Domein.DTOs;

namespace CadeaubonnenProject.Domein.Interfaces;

public interface ICadeaubonRepository
{
    CadeaubonDto GetById(int id);

    IEnumerable<CadeaubonDto> GetAll(int gebruikersId);

    int Add(CadeaubonDto cadeaubonDto, int gebruikerId);
}
