using Classwork21_PizzaStar_ASP.NET.Models.Cart;
using Classwork21_PizzaStar_ASP.NET.Models;

namespace Classwork21_PizzaStar_ASP.NET.Interfaces
{
    public interface ICart
    {
        string ShopCartId { get; set; }
        Task<int> GetShopCartItemsCountAsync();
        Task<IEnumerable<ShopCartItem>> GetShopCartItemsAsync();
        Task<ShopCartItem> GetShopCartItemAsync(int shopCartItemId);
        Task AddToCartAsync(Product product, int quantity);
        Task RemoveFromCartAsync(ShopCartItem shopCartItem);
        Task UpdateFromCartAsync(ShopCartItem shopCartItem);
        Task ClearCartAsync();
    }

}
