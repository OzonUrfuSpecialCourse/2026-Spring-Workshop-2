using FluentValidation;
using UrFuServerPersons.Application;
using UrFuServerPersons.Application.Implementation;
using UrFuServerPersons.Infrastructure;
using UrFuServerPersons.Infrastructure.Implementation;
using UrFuServerPersons.Presentation.Validators;

namespace UrFuServerPersons.Presentation;

public class Startup
{
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddSwaggerGen();
        services.AddSingleton<IPersonService, PersonService>();
        services.AddSingleton<IPersonRepository, PersonRepository>();
        services.AddSingleton<StorageMock>();
        services.AddGrpc();
        services.AddGrpcReflection();
        services.AddValidatorsFromAssemblyContaining(typeof(FirstValidator));
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseRouting();
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGrpcService<PersonServiceProto>();
        });
    }
}