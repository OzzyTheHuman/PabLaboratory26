using AppCore.Interfaces;
using Infrastructure.Memory;

namespace WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();
        //kontener tworzy instancje abysmy nie musieli tego robic
        builder.Services.AddSingleton<ICustomerServiceOLD, MemoryCustomerServiceOld>();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapGet("/api/customers", (ICustomerServiceOLD serviceOld ,HttpContext httpContext) =>
            {
                return serviceOld.GetCustomers();
            })
            .WithName("GetCustomers");

        app.Run();
    }
}