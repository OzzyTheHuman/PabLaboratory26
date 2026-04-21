using AppCore.Interfaces;
using AppCore.Module;
using AppCore.Services;
using Infrastructure.Memory;
using Infrastructure;


namespace WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // Exception handler
        builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
        builder.Services.AddProblemDetails();
        
        builder.Services.AddControllers(); 
        
        // Add services to the container.
        builder.Services.AddAuthorization();
        
        // moduł Contacts z walidatorami
        builder.Services.AddContactsModule(builder.Configuration);
        
        //kontener tworzy instancje abysmy nie musieli tego robic
        builder.Services.AddContactsEfModule(builder.Configuration);
        
        // builder.Services.AddContactsMemoryModule();  albo Ef albo Memory
        
        /*
        //builder.Services.AddSingleton<ICustomerServiceOLD, MemoryCustomerServiceOld>();
        builder.Services.AddSingleton<ICompanyRepositoryAsync, MemoryCompanyRepository>();
        builder.Services.AddSingleton<IContactRepositoryAsync, MemoryContactRepository>();
        builder.Services.AddSingleton<IContactUnitOfWork, MemoryContactUnitOfWork>();
        builder.Services.AddSingleton<IOrganizationRepositoryAsync, MemoryOrganizationRepository>();
        builder.Services.AddSingleton<IPersonRepositoryAsync, MemoryPersonRepository>();
        builder.Services.AddSingleton<IPersonService, PersonService>();
        */
        
        
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();
        
        // Exception handler
        app.UseExceptionHandler();
        
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}