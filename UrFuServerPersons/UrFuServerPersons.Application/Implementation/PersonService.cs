using UrFuServerPersons.Domain;
using UrFuServerPersons.Infrastructure;

namespace UrFuServerPersons.Application.Implementation;

public class PersonService(IPersonRepository personRepository) : IPersonService
{
    private readonly IPersonRepository _personRepository = personRepository;
    
    public void AddPerson(Person person)
    {
        _personRepository.Add(person);
    }
    
    public Person GetPerson(Guid id)
    {
        var person = _personRepository.Get(id);
        if (person == null)
        {
            throw new Exception();
        }

        return _personRepository.Get(id)!;
    }
}