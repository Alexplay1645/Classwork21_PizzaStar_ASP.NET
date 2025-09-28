using System.Diagnostics;
using Classwork21_PizzaStar_ASP.NET.Interfaces;
using Classwork21_PizzaStar_ASP.NET.Models;
using Classwork21_PizzaStar_ASP.NET.Models.Pages;
using Classwork21_PizzaStar_ASP.NET.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Classwork21_PizzaStar_ASP.NET.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProduct _products;
        private readonly ICategory _categories;

        public HomeController(IProduct products, ICategory categories)
        {
            _products = products;
            _categories = categories;
        }

        [Route("/product")]
        [HttpGet]
        public async Task<IActionResult> GetProduct(int productId, string? returnUrl)
        {
            if (productId > 0)
            {
                var currentProduct = await _products.GetProductWithCategoryAsync(productId);
                if (currentProduct != null)
                {
                    //Что бы не была установлена активной главная страница.
                    ViewBag.CategoryId = double.NaN;
                    return View(new CurrentProductViewModel
                    {
                        Product = currentProduct,
                        ReturnUrl = returnUrl
                    });
                }
            }
            return NotFound();
        }


    }

}
