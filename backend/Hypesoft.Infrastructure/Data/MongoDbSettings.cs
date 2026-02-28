namespace Hypesoft.Infrastructure.Data;

/// <summary>
/// Configurações de conexão com o MongoDB. Lidas da seção "MongoDb" do appsettings.json.
/// </summary>
public class MongoDbSettings
{
    public const string SectionName = "MongoDb";
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "ProductManagement";
}
