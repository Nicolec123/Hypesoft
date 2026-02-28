using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Hypesoft.Infrastructure.Data;

/// <summary>
/// Contexto de acesso ao MongoDB. Configurado via MongoDbSettings (ConnectionString, DatabaseName).
/// Usado pelos repositórios para obter coleções.
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    /// <summary>Retorna a coleção MongoDB com o nome especificado para o tipo T.</summary>
    public IMongoCollection<T> GetCollection<T>(string name) => _database.GetCollection<T>(name);
}
