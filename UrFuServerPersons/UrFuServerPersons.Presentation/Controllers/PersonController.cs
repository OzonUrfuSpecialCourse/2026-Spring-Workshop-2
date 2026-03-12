using Microsoft.AspNetCore.Mvc;
using UrFuServerPersons.Application;
using UrFuServerPersons.Presentation.Mappers;
using UrFuServerPersons.Presentation.Models;

namespace UrFuServerPersons.Presentation.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class PersonController : ControllerBase
{
    private readonly IPersonService _personService;

    public PersonController(IPersonService personService)
    {
        _personService = personService;
    }
    
    [HttpGet("[action]")]
    public IActionResult Get([FromQuery] Guid id)
    {
        var person = _personService.GetPerson(id);
        return Ok(person.ToHttp());
    }
    
    [HttpPost("[action]")]
    public IActionResult Add(PersonRequest request)
    {
        _personService.AddPerson(request.ToDomain());
        return Ok();
    }
}