using System.Text.RegularExpressions;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Exceptions;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using Hypesoft.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Hypesoft.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de categorias usando MongoDB.
/// Responsável por todas as operações de persistência na coleção "categories".
/// Índice único case-insensitive no nome impede duplicatas.
/// </summary>
public class CategoryRepository(MongoDbContext context) : ICategoryRepository
{
    private readonly IMongoCollection<Category> _collection = context.GetCollection<Category>("categories");

    /// <summary>Cria índice único no nome (case-insensitive). Ignora falha se já existirem duplicatas.</summary>
    public async Task EnsureUniqueNameIndexAsync(CancellationToken ct = default)
    {
        try
        {
            var keys = Builders<Category>.IndexKeys.Ascending(c => c.Name);
            var options = new CreateIndexOptions
            {
                Unique = true,
                Collation = new Collation("en", strength: CollationStrength.Secondary)
            };
            await _collection.Indexes.CreateOneAsync(new CreateIndexModel<Category>(keys, options), cancellationToken: ct);
        }
        catch (MongoCommandException)
        {
            // Índice já existe, conflito ou duplicatas - app-level check continua ativo
        }
        catch (MongoBulkWriteException)
        {
            // Duplicatas existentes - índice não pode ser criado
        }
    }

    /// <summary>Busca uma categoria pelo ID. Retorna null se não encontrada.</summary>
    public async Task<Category?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var filter = Builders<Category>.Filter.Eq(c => c.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    /// <summary>Busca uma categoria pelo nome (case-insensitive). Retorna null se não encontrada.</summary>
    public async Task<Category?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        var filter = Builders<Category>.Filter.Regex(c => c.Name, new BsonRegularExpression($"^{Regex.Escape(name)}$", "i"));
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    /// <summary>Lista todas as categorias ordenadas por nome.</summary>
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
    {
        return await _collection.Find(_ => true).SortBy(c => c.Name).ToListAsync(ct);
    }

    public async Task<Category> CreateAsync(Category category, CancellationToken ct = default)
    {
        category.Id = ObjectId.GenerateNewId().ToString();
        category.CreatedAt = DateTime.UtcNow;
        try
        {
            await _collection.InsertOneAsync(category, cancellationToken: ct);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Code == 11000)
        {
            // Duplicata no índice único - buscar existente e lançar exceção compatível
            var existing = await GetByNameAsync(category.Name, ct);
            if (existing != null)
                throw new CategoryExistsException(new CategoryDto(existing.Id, existing.Name, existing.Description, existing.CreatedAt));
            throw;
        }
        return category;
    }

    public async Task<Category?> UpdateAsync(Category category, CancellationToken ct = default)
    {
        var filter = Builders<Category>.Filter.Eq(c => c.Id, category.Id);
        var result = await _collection.ReplaceOneAsync(filter, category, cancellationToken: ct);
        return result.ModifiedCount > 0 ? category : null;
    }

    /// <summary>Remove categoria pelo ID. Retorna true se removida, false se não encontrada.</summary>
    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        var filter = Builders<Category>.Filter.Eq(c => c.Id, id);
        var result = await _collection.DeleteOneAsync(filter, ct);
        return result.DeletedCount > 0;
    }
}
