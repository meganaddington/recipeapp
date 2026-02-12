using GrandmaRecipes.Application.Contracts;
using GrandmaRecipes.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace GrandmaRecipes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var conn = configuration.GetConnectionString("DefaultConnection")
                   ?? throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(conn));

        // Register your services implemented in Infrastructure
        services.AddScoped<IRecipeService, RecipeService>();

        return services;
    }
}
