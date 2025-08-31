using CadeaubonnenProject.Domein.DTOs;

namespace CadeaubonnenProject.Domein.Interfaces;

public interface ITransactieRepository
{

    void Add(TransactieDto transactieDto, CadeaubonDto cadeaubonDto);
    IEnumerable<TransactieDto> GetAll(CadeaubonDto cadeaubonDto);

}
