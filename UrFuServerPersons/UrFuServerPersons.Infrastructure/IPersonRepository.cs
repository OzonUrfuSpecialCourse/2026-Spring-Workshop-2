using UrFuServerPersons.Domain;

namespace UrFuServerPersons.Infrastructure;

public interface IPersonRepository
{
    void Add(Person good);

    Person? Get(Guid id);
}