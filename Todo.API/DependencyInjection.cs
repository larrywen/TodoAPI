using Microsoft.EntityFrameworkCore;
using Todo.Application;
using Todo.Application.Contracts;
using Todo.Application.Implementation;
using Todo.Domain.RepositoryInterface;
using Todo.Infrastructure;
using Todo.Infrastructure.Mappers;
using Todo.Infrastructure.Persistence.Entities;
using Todo.Infrastructure.Repository;

namespace Todo.API;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add your infrastructure services here
        var connectionString = configuration.GetConnectionString("DatabaseConnection");
        services.AddDbContext<TodoAppDbContext>(options =>
            options.UseSqlServer(connectionString));

        //services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); // register all mapping profiles in the current assembly
        services.AddAutoMapper(typeof(InfraAssemblyMarker).Assembly); // resgiter all mapping profiles in the assembly where InfraAssemblyMarker is defined
        
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ApplicationMarker).Assembly); // resgiter all mapping profiles in the assembly where InfraAssemblyMarker is defined

        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
