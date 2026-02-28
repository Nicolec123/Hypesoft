using Hypesoft.Domain.Repositories;
using Hypesoft.Infrastructure.Data;
using Hypesoft.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hypesoft.Infrastructure.Extensions;

/// <summary>
/// Extensões para registrar serviços da camada Infrastructure no DI.
/// Registra: MongoDbSettings, MongoDbContext, ProductRepository, CategoryRepository.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Configura MongoDB e registra repositórios. Chamado em Program.cs.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(
            configuration.GetSection(MongoDbSettings.SectionName));

        services.AddSingleton<MongoDbContext>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}
