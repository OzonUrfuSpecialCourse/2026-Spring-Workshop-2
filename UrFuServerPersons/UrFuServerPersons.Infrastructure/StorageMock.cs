using System.Collections.Concurrent;
using UrFuServerPersons.Domain;

namespace UrFuServerPersons.Infrastructure;

public class StorageMock
{
    private readonly ConcurrentDictionary<Guid, Person> _storage = new();

    public void AddPerson(Person good)
    {
        _storage.TryAdd(good.Id, good);
    }

    public Person? GetPerson(Guid id)
    {
        return _storage.GetValueOrDefault(id);
    }
}