using Classwork21_PizzaStar_ASP.NET.Models.Pages;
using Classwork21_PizzaStar_ASP.NET.Models;

namespace Classwork21_PizzaStar_ASP.NET.Interfaces
{
    public interface ICategory
    {
        PagedList<Category> GetAllCategories(QueryOptions options);
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category> GetCategoryAsync(int id);
        Task AddCategoryAsync(Category category);
        Task DeleteCategoryAsync(Category category);
        Task EditCategoryAsync(Category category);
    }
}
