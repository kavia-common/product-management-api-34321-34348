using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    // PUBLIC_INTERFACE
    /// <summary>
    /// Product DTO for create/update operations.
    /// </summary>
    public sealed class ProductDto
    {
        /// <summary>Name of the product.</summary>
        [Required]
        [MinLength(1, ErrorMessage = "Name is required")]
        public string? Name { get; set; }

        /// <summary>Unit price (>= 0).</summary>
        [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative")]
        public decimal Price { get; set; }

        /// <summary>Available quantity (>= 0).</summary>
        [Range(0, int.MaxValue, ErrorMessage = "Quantity must be non-negative")]
        public int Quantity { get; set; }
    }

    // PUBLIC_INTERFACE
    /// <summary>
    /// Product model.
    /// </summary>
    public sealed class Product
    {
        /// <summary>Unique identifier.</summary>
        public int Id { get; set; }

        /// <summary>Name of the product.</summary>
        public required string Name { get; set; }

        /// <summary>Unit price.</summary>
        public decimal Price { get; set; }

        /// <summary>Quantity available.</summary>
        public int Quantity { get; set; }
    }

    // PUBLIC_INTERFACE
    /// <summary>
    /// Repository contract for products.
    /// </summary>
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? Get(int id);
        Product Add(Product product);
        bool Update(int id, Product product);
        bool Delete(int id);
    }

    /// <summary>
    /// In-memory repository implementation for products.
    /// </summary>
    public sealed class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();
        private int _nextId = 1;

        public InMemoryProductRepository()
        {
            // Seed with a couple of products for convenience
            Add(new Product { Name = "Sample Widget", Price = 9.99m, Quantity = 100 });
            Add(new Product { Name = "Pro Gadget", Price = 49.5m, Quantity = 20 });
        }

        public IEnumerable<Product> GetAll() => _products;

        public Product? Get(int id) => _products.FirstOrDefault(p => p.Id == id);

        public Product Add(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }

        public bool Update(int id, Product product)
        {
            var existing = Get(id);
            if (existing is null) return false;
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Quantity = product.Quantity;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = Get(id);
            if (existing is null) return false;
            _products.Remove(existing);
            return true;
        }
    }
}
