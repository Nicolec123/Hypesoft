using FluentValidation;
using Hypesoft.Application.Behaviors;
using Hypesoft.Application.Validators;
using Hypesoft.Infrastructure.Extensions;
using MediatR;

// ========== CONFIGURAÇÃO DA API ==========
// Fluxo geral: Request → Controller → MediatR → ValidationBehavior → Handler → Repository → MongoDB

var builder = WebApplication.CreateBuilder(args);

// Filtros de exceção: GlobalExceptionFilter (500) roda por último; Validation e CategoryExists tratam 400/409
builder.Services.AddControllers(options =>
{
    options.Filters.Add<Hypesoft.API.Filters.GlobalExceptionFilter>();
    options.Filters.Add<Hypesoft.API.Filters.ValidationExceptionFilter>();
    options.Filters.Add<Hypesoft.API.Filters.CategoryExistsExceptionFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new Hypesoft.API.Json.DateTimeBrazilJsonConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Hypesoft Product Management API", Version = "v1" });
});

// MongoDB + Repositórios (ProductRepository, CategoryRepository)
builder.Services.AddInfrastructure(builder.Configuration);

// MediatR: registra Commands, Queries e Handlers da Application
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Hypesoft.Application.Commands.Products.CreateProductCommand).Assembly));

// FluentValidation: registra todos os validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

// Pipeline: ValidationBehavior executa antes de cada Handler
builder.Services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// CORS: permite requisições do frontend (localhost:3000)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["Cors:AllowedOrigins"] ?? "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Seed inicial: cria categorias padrão (Eletrônicos, Vestuário, Alimentos) se o banco estiver vazio
await SeedDataIfEmpty(app);

// Índice único no nome das categorias (case-insensitive) - impede duplicatas
await EnsureCategoryUniqueIndex(app);

// Índices em produtos (CategoryId, StockQuantity, Name) para consultas rápidas
await EnsureProductIndexes(app);

app.Run();

/// <summary>
/// Verifica se existem categorias. Se não houver nenhuma, cria 3 categorias padrão.
/// Executado uma vez na inicialização da aplicação.
/// </summary>
static async Task SeedDataIfEmpty(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var categoryRepo = scope.ServiceProvider.GetRequiredService<Hypesoft.Domain.Repositories.ICategoryRepository>();
    var categories = await categoryRepo.GetAllAsync();
    if (categories.Count == 0)
    {
        await categoryRepo.CreateAsync(new Hypesoft.Domain.Entities.Category
        {
            Name = "Eletrônicos",
            Description = "Produtos eletrônicos"
        });
        await categoryRepo.CreateAsync(new Hypesoft.Domain.Entities.Category
        {
            Name = "Vestuário",
            Description = "Roupas e acessórios"
        });
        await categoryRepo.CreateAsync(new Hypesoft.Domain.Entities.Category
        {
            Name = "Alimentos",
            Description = "Produtos alimentícios"
        });
    }
}

/// <summary>
/// Cria índice único case-insensitive no nome das categorias.
/// Se já existirem duplicatas no banco, o índice não é criado (a verificação em app continua ativa).
/// </summary>
static async Task EnsureCategoryUniqueIndex(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var categoryRepo = scope.ServiceProvider.GetRequiredService<Hypesoft.Domain.Repositories.ICategoryRepository>();
    await categoryRepo.EnsureUniqueNameIndexAsync();
}

/// <summary>
/// Cria índices na coleção de produtos para melhor performance nas consultas.
/// </summary>
static async Task EnsureProductIndexes(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var productRepo = scope.ServiceProvider.GetRequiredService<Hypesoft.Domain.Repositories.IProductRepository>();
    await productRepo.EnsureIndexesAsync();
}
