using Microsoft.EntityFrameworkCore;
using Todo.Infrastructure.Persistence.Entities;

namespace Todo.API;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add your infrastructure services here
        var connectionString = configuration.GetConnectionString("DatabaseConnection");
        services.AddDbContext<TodoAppDbContext>(options =>
            options.UseSqlServer(connectionString));
        return services;
    }
}
