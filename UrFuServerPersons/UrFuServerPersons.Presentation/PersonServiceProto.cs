using Grpc.Core;
using PersonServiceGrpc.Grpc;
using UrFuServerPersons.Application;
using UrFuServerPersons.Presentation.Mappers;

namespace UrFuServerPersons.Presentation;

public class PersonServiceProto : PersonServiceGrpc.Grpc.PersonServiceGrpc.PersonServiceGrpcBase
{
    private readonly IPersonService _personService;

    public PersonServiceProto(IPersonService personService)
    {
        _personService = personService;
    }
    
    public override Task<GetPersonResponse> GetPerson(GetPersonRequest request, ServerCallContext context)
    {
        var personDomain = _personService.GetPerson(Guid.Parse(request.Id));
        return Task.FromResult(personDomain.ToGrpc());
    }
}