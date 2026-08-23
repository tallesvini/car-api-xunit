using CarApi.Db;
using CarApi.Services;
using Microsoft.EntityFrameworkCore;

namespace CarApi.Extensions;

internal static class ApiExtensions
{
    public static void AddDependencies(this IServiceCollection services)
    {
        services.AddTransient<ICarChassiValidatorService, CarChassiValidatorService>();

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlite("DataSource=Fundamentos.db");
        });

        services.AddMediatR(options => options.RegisterServicesFromAssembly(typeof(ApiExtensions).Assembly));
    }

    public static void InitializeDb(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.OpenConnection();
        dbContext.Database.EnsureCreated();
    }
}