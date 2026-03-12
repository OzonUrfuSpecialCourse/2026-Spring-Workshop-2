using UrFuServerPersons.Domain;

namespace UrFuServerPersons.Infrastructure.Implementation;

public class PersonRepository(StorageMock storageMock) : IPersonRepository
{
    private readonly StorageMock _storageMock = storageMock;

    public void Add(Person good)
    {
        _storageMock.AddPerson(good);
    }

    public Person? Get(Guid id)
    {
        return _storageMock.GetPerson(id);
    }
}