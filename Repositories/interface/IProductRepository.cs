using ekart.Models;

namespace ekart.Repositories
{
    public interface IProductRepository
    {
        List<Product> GetProducts();
        Product? GetById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
    }
}
