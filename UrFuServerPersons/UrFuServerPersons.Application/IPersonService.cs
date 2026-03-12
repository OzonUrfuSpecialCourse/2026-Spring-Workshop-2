using UrFuServerPersons.Domain;

namespace UrFuServerPersons.Application;

public interface IPersonService
{
    void AddPerson(Person person);

    Person GetPerson(Guid id);
}