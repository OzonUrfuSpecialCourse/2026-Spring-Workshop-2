using PersonServiceGrpc.Grpc;
using UrFuServerPersons.Domain;
using UrFuServerPersons.Presentation.Models;

namespace UrFuServerPersons.Presentation.Mappers;

public static class MapperDefault
{
    public static Person ToDomain(this PersonRequest request)
    {
        return new Person(request.Id, request.Name!, request.Email!);
    }

    public static PersonResponse ToHttp(this Person person)
    {
        return new PersonResponse{ Name = person.Name, Email = person.Email };
    }
    
    public static GetPersonResponse ToGrpc(this Person person)
    {
        return new GetPersonResponse{ Id = person.Id.ToString(), Name = person.Name, Email = person.Email };
    }
}