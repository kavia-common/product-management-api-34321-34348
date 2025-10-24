using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "Product Management API";
    settings.Description = "REST API for CRUD operations on products";
    settings.Version = "v1";
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowCredentials()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register in-memory repository as singleton so data persists during app lifetime.
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

var app = builder.Build();

// Use CORS
app.UseCors("AllowAll");

// Configure OpenAPI/Swagger
app.UseOpenApi();
app.UseSwaggerUi(config =>
{
    config.Path = "/docs";
});

// Health check endpoint
app.MapGet("/", () => Results.Ok(new { message = "Healthy" }))
   .WithName("Health");

// Minimal API endpoints for /products
var products = app.MapGroup("/products").WithTags("Products");

// GET /products
products.MapGet("/", ([FromServices] IProductRepository repo) =>
{
    var list = repo.GetAll();
    return Results.Ok(list);
})
.WithName("GetProducts")

.Produces<IEnumerable<Product>>(StatusCodes.Status200OK);

// GET /products/{id}
products.MapGet("/{id:int}", ([FromRoute] int id, [FromServices] IProductRepository repo) =>
{
    var product = repo.Get(id);
    return product is null ? Results.NotFound() : Results.Ok(product);
})
.WithName("GetProductById")

.Produces<Product>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

// POST /products
products.MapPost("/", ([FromBody] ProductDto dto, [FromServices] IProductRepository repo, HttpContext http) =>
{
    var validationErrors = Validate(dto);
    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new { errors = validationErrors });
    }

    var created = repo.Add(new Product
    {
        Name = dto.Name!.Trim(),
        Price = dto.Price,
        Quantity = dto.Quantity
    });

    var location = $"{http.Request.Scheme}://{http.Request.Host}/products/{created.Id}";
    return Results.Created(location, created);
})
.WithName("CreateProduct")

.Produces<Product>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest);

// PUT /products/{id}
products.MapPut("/{id:int}", ([FromRoute] int id, [FromBody] ProductDto dto, [FromServices] IProductRepository repo) =>
{
    var validationErrors = Validate(dto);
    if (validationErrors.Count > 0)
    {
        return Results.BadRequest(new { errors = validationErrors });
    }

    var updated = repo.Update(id, new Product
    {
        Id = id,
        Name = dto.Name!.Trim(),
        Price = dto.Price,
        Quantity = dto.Quantity
    });

    return updated ? Results.NoContent() : Results.NotFound();
})
.WithName("UpdateProduct")

.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status400BadRequest);

// DELETE /products/{id}
products.MapDelete("/{id:int}", ([FromRoute] int id, [FromServices] IProductRepository repo) =>
{
    var deleted = repo.Delete(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteProduct")

.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

// Validation helper
static List<string> Validate(ProductDto dto)
{
    var errors = new List<string>();
    if (string.IsNullOrWhiteSpace(dto.Name))
        errors.Add("Name is required.");
    if (dto.Price < 0)
        errors.Add("Price must be non-negative.");
    if (dto.Quantity < 0)
        errors.Add("Quantity must be non-negative.");
    return errors;
}

app.Run("http://0.0.0.0:3001");