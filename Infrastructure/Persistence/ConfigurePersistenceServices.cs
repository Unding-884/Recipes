using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(configuration.GetConnectionString("DefaultConnection"));
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(w => w.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning)));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<CategoryRepository>();
        services.AddScoped<ICategoryRepository>(provider => provider.GetRequiredService<CategoryRepository>());
        services.AddScoped<ICategoryQueries>(provider => provider.GetRequiredService<CategoryRepository>());

        services.AddScoped<RecipeRepository>();
        services.AddScoped<IRecipeRepository>(provider => provider.GetRequiredService<RecipeRepository>());
        services.AddScoped<IRecipeQueries>(provider => provider.GetRequiredService<RecipeRepository>());

        services.AddScoped<IngredientRepository>();
        services.AddScoped<IIngredientRepository>(provider => provider.GetRequiredService<IngredientRepository>());
        services.AddScoped<IIngredientQueries>(provider => provider.GetRequiredService<IngredientRepository>());

        services.AddScoped<StepRepository>();
        services.AddScoped<IStepRepository>(provider => provider.GetRequiredService<StepRepository>());
        services.AddScoped<IStepQueries>(provider => provider.GetRequiredService<StepRepository>());

        services.AddScoped<RecipeCommentRepository>();
        services.AddScoped<IRecipeCommentRepository>(provider => provider.GetRequiredService<RecipeCommentRepository>());
        services.AddScoped<IRecipeCommentQueries>(provider => provider.GetRequiredService<RecipeCommentRepository>());

        services.AddScoped<CategoryRecipeRepository>();
        services.AddScoped<ICategoryRecipeRepository>(provider => provider.GetRequiredService<CategoryRecipeRepository>());
        services.AddScoped<ICategoryRecipeQueries>(provider => provider.GetRequiredService<CategoryRecipeRepository>());
    }
}