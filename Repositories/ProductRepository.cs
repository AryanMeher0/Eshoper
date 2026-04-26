using ekart.Models;

namespace ekart.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 50000, Stock = 10, SellerId = 1 },
            new Product { Id = 2, Name = "Phone", Description = "Smartphone", Price = 20000, Stock = 20, SellerId = 2 }
        };
        private static int _idCounter = 3;

        public List<Product> GetProducts() => _products;

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void AddProduct(Product product)
        {
            product.Id = _idCounter++;
            _products.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index == -1) throw new KeyNotFoundException("Product not found");
            _products[index] = product;
        }

        public void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id)
                ?? throw new KeyNotFoundException("Product not found");
            _products.Remove(product);
        }
    }
}
