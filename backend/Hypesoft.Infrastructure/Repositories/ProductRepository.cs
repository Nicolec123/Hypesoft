using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using Hypesoft.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Hypesoft.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de produtos usando MongoDB.
/// Responsável por todas as operações de persistência na coleção "products".
/// </summary>
public class ProductRepository(MongoDbContext context) : IProductRepository
{
    private readonly IMongoCollection<Product> _collection = context.GetCollection<Product>("products");

    /// <summary>Busca um produto pelo ID. Retorna null se não encontrado.</summary>
    public async Task<Product?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    /// <summary>Lista produtos com paginação, busca por nome (regex case-insensitive) e filtro por categoria. Ordena por CreatedAt descendente.</summary>
    public async Task<IReadOnlyList<Product>> GetAllAsync(int page, int pageSize, string? search, string? categoryId, CancellationToken ct = default)
    {
        var filter = BuildFilter(search, categoryId);
        var skip = (page - 1) * pageSize;
        return await _collection
            .Find(filter)
            .SortByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync(ct);
    }

    /// <summary>Conta total de produtos que atendem aos filtros (search, categoryId). Usado para paginação.</summary>
    public async Task<int> CountAsync(string? search, string? categoryId, CancellationToken ct = default)
    {
        var filter = BuildFilter(search, categoryId);
        return (int)await _collection.CountDocumentsAsync(filter, cancellationToken: ct);
    }

    /// <summary>Insere novo produto. Gera Id (ObjectId) e define CreatedAt/UpdatedAt automaticamente.</summary>
    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        product.Id = ObjectId.GenerateNewId().ToString();
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;
        await _collection.InsertOneAsync(product, cancellationToken: ct);
        return product;
    }

    public async Task<Product?> UpdateAsync(Product product, CancellationToken ct = default)
    {
        product.UpdatedAt = DateTime.UtcNow;
        var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
        var result = await _collection.ReplaceOneAsync(filter, product, cancellationToken: ct);
        return result.ModifiedCount > 0 ? product : null;
    }

    /// <summary>Remove produto pelo ID. Retorna true se removido, false se não encontrado.</summary>
    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var filter = Builders<Product>.Filter.Eq(p => p.Id, id);
        var result = await _collection.DeleteOneAsync(filter, ct);
        return result.DeletedCount > 0;
    }

    /// <summary>Retorna produtos com estoque menor que o threshold. Usado no dashboard para alertas.</summary>
    public async Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold = 10, CancellationToken ct = default)
    {
        var filter = Builders<Product>.Filter.Lt(p => p.StockQuantity, threshold);
        return await _collection.Find(filter).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<(string CategoryId, int Count)>> GetProductsByCategoryAsync(CancellationToken ct = default)
    {
        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", "$CategoryId" },
                { "count", new BsonDocument("$sum", 1) }
            }),
            new BsonDocument("$project", new BsonDocument
            {
                { "CategoryId", "$_id" },
                { "Count", "$count" },
                { "_id", 0 }
            })
        };
        var results = await _collection.Aggregate<BsonDocument>(pipeline).ToListAsync(ct);
        return results.Select(r => (r["CategoryId"].AsString, r["Count"].AsInt32)).ToList();
    }

    /// <summary>Totais para dashboard em uma única agregação (não carrega todos os produtos).</summary>
    public async Task<(int TotalCount, decimal TotalStockValue)> GetDashboardTotalsAsync(CancellationToken ct = default)
    {
        // $multiply exige números; Price pode vir como Decimal128. Convertemos para double na pipeline.
        var pipeline = new[]
        {
            new BsonDocument("$group", new BsonDocument
            {
                { "_id", (BsonValue)BsonNull.Value },
                { "totalCount", new BsonDocument("$sum", 1) },
                {
                    "totalStockValue",
                    new BsonDocument("$sum", new BsonDocument("$multiply", new BsonArray
                    {
                        new BsonDocument("$convert", new BsonDocument { { "input", "$Price" }, { "to", "double" }, { "onError", 0 }, { "onNull", 0 } }),
                        new BsonDocument("$convert", new BsonDocument { { "input", "$StockQuantity" }, { "to", "double" }, { "onError", 0 }, { "onNull", 0 } })
                    }))
                }
            })
        };
        var cursor = await _collection.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync(ct);
        if (cursor == null)
            return (0, 0);
        var totalCount = cursor.GetValue("totalCount", 0).ToInt32();
        var totalStockValue = (decimal)cursor.GetValue("totalStockValue", 0).ToDouble();
        return (totalCount, totalStockValue);
    }

    /// <summary>Cria índices para melhor performance: CategoryId, StockQuantity, Name (busca).</summary>
    public async Task EnsureIndexesAsync(CancellationToken ct = default)
    {
        var indexes = new[]
        {
            Builders<Product>.IndexKeys.Ascending(p => p.CategoryId),
            Builders<Product>.IndexKeys.Ascending(p => p.StockQuantity),
            Builders<Product>.IndexKeys.Ascending(p => p.Name)
        };
        foreach (var keys in indexes)
        {
            try
            {
                await _collection.Indexes.CreateOneAsync(new CreateIndexModel<Product>(keys), cancellationToken: ct);
            }
            catch (MongoCommandException)
            {
                // Índice já existe
            }
        }
    }

    /// <summary>Monta filtro MongoDB: busca por nome (regex) e/ou categoryId. Retorna Empty se nenhum filtro.</summary>
    private static FilterDefinition<Product> BuildFilter(string? search, string? categoryId)
    {
        var builder = Builders<Product>.Filter;
        var filters = new List<FilterDefinition<Product>>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchFilter = builder.Regex(p => p.Name, new BsonRegularExpression(search, "i"));
            filters.Add(searchFilter);
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
        {
            filters.Add(builder.Eq(p => p.CategoryId, categoryId));
        }

        return filters.Count > 0 ? builder.And(filters) : builder.Empty;
    }
}
