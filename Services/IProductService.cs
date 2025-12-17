using HandMadeMarket.Models;

namespace HandMadeMarket.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        List<Product> GetProductsByCategory(string category);
        List<Product> SortProducts(List<Product> products, string sortBy);
        Product? GetProductById(int id);
    }
}
