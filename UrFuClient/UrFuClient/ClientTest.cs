using Microsoft.AspNetCore.Mvc;
using PersonServiceGrpc.Grpc;

namespace UrFuClient;

[ApiController]
[Route("[controller]")]
public class ClientTest : ControllerBase
{
    private readonly PersonServiceGrpc.Grpc.PersonServiceGrpc.PersonServiceGrpcClient _client;

    public ClientTest(PersonServiceGrpc.Grpc.PersonServiceGrpc.PersonServiceGrpcClient client)
    {
        _client = client;
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> Get(string id)
    {
        var response = await _client.GetPersonAsync(new GetPersonRequest
        {
            Id = id
        });
        
        
        return Ok(response.Name);
    }
}