namespace UrFuServerPersons.Presentation.Models;

public class PersonRequest
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }
}