namespace Hypesoft.Domain.Entities;

/// <summary>
/// Entidade de domínio que representa uma categoria de produtos.
/// Persistida na coleção "categories" do MongoDB.
/// </summary>
public class Category
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
