using Classwork21_PizzaStar_ASP.NET.Models.Pages;
using Classwork21_PizzaStar_ASP.NET.Models;

namespace Classwork21_PizzaStar_ASP.NET.Interfaces
{
    public interface IProduct
    {
        PagedList<Product> GetAllProductsByCategory(QueryOptions options, int categoryId);
        Task<Product> GetProductAsync(int id);
        Task<Product> GetProductWithCategoryAsync(int id);
        Task AddProductAsync(Product product);
        Task DeleteProductAsync(Product product);
        Task EditProductAsync(Product product);
        string? GetAllProducts(QueryOptions options);
    }

}
