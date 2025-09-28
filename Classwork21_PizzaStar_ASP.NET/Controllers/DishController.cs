using Classwork21_PizzaStar_ASP.NET.Interfaces;
using Classwork21_PizzaStar_ASP.NET.Models;
using Classwork21_PizzaStar_ASP.NET.Models.Pages;
using Classwork21_PizzaStar_ASP.NET.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Classwork21_PizzaStar_ASP.NET.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class DishController : Controller
    {
        private readonly IProduct _products;
        private readonly ICategory _categories;
        private readonly IWebHostEnvironment _appEnvironment;

        public DishController(IProduct products, ICategory categories, IWebHostEnvironment appEnvironment)
        {
            _products = products;
            _appEnvironment = appEnvironment;
            _categories = categories;
        }


        [Route("/panel/create-product")]
        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            var categories = await _categories.GetAllCategoriesAsync();
            return View(new ProductViewModel
            {
                AllCategories = new SelectList(categories, "Id", "Name")
            });
        }

        [Route("/panel/create-product")]
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> CreateProduct(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                productViewModel.DateOfPublication = DateTime.Now;
                var currentProduct = new Product
                {
                    Name = productViewModel.Name!,
                    Description = productViewModel.Description!,
                    Type = productViewModel.Type,
                    Brand = productViewModel.Brand,
                    Calories = productViewModel.Calories,
                    Price = productViewModel.Price,
                    Weight = productViewModel.Weight,
                    CategoryId = productViewModel.CategoryId,
                    DateOfPublication = DateTime.Now
                };
                if (productViewModel.File != null)
                {
                    string fileName = productViewModel.File.FileName;
                    if (fileName.Contains("\\"))
                    {
                        fileName = fileName.Substring(fileName.LastIndexOf('\\') + 1);
                    }
                    string filePath = "/productFiles/" + Guid.NewGuid().ToString() + fileName;
                    currentProduct.Image = filePath;

                    using (var fileStream = new FileStream(_appEnvironment.WebRootPath + filePath, FileMode.Create))
                    {
                        await productViewModel.File.CopyToAsync(fileStream);
                    }
                }
                await _products.AddProductAsync(currentProduct);
                return RedirectToAction(nameof(Dishes));
            }
            return View(productViewModel);
        }

        [Route("/panel/edit-product")]
        [HttpGet]
        public async Task<IActionResult> EditProduct(int productId)
        {
            var currentProduct = await _products.GetProductAsync(productId);
            if (currentProduct != null)
            {
                var categories = await _categories.GetAllCategoriesAsync();
                ProductViewModel productViewModel = new ProductViewModel
                {
                    Id = currentProduct.Id,
                    Name = currentProduct.Name,
                    Image = currentProduct.Image,
                    Description = currentProduct.Description,
                    Brand = currentProduct.Brand,
                    Calories = currentProduct.Calories,
                    Price = currentProduct.Price,
                    Type = currentProduct.Type,
                    Weight = currentProduct.Weight,
                    CategoryId = currentProduct.CategoryId,
                    AllCategories = new SelectList(categories, "Id", "Name")
                };
                return View(productViewModel);
            }
            return NotFound();
        }

        [Route("/panel/edit-product")]
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> EditProduct(ProductViewModel productViewModel)
        {
            if (ModelState.IsValid)
            {
                var selectedProduct = await _products.GetProductAsync(productViewModel.Id ?? 0);
                if (selectedProduct == null)
                {
                    return NotFound();
                }
                var currentProduct = new Product
                {
                    Id = productViewModel.Id ?? 0,
                    Name = productViewModel.Name!,
                    Description = productViewModel.Description!,
                    Image = selectedProduct.Image,
                    Brand = productViewModel.Brand,
                    Calories = productViewModel.Calories,
                    Price = productViewModel.Price,
                    Type = productViewModel.Type,
                    Weight = productViewModel.Weight,
                    CategoryId = productViewModel.CategoryId
                };
                if (productViewModel.File != null)
                {
                    if (selectedProduct.Image != null)
                    {
                        if (System.IO.File.Exists(_appEnvironment.WebRootPath + selectedProduct.Image))
                        {
                            System.IO.File.Delete(_appEnvironment.WebRootPath + selectedProduct.Image);
                        }
                    }
                    string fileName = productViewModel.File.FileName;
                    if (fileName.Contains("\\"))
                    {
                        fileName = fileName.Substring(fileName.LastIndexOf('\\') + 1);
                    }
                    string filePath = "/productFiles/" + Guid.NewGuid().ToString() + fileName;
                    currentProduct.Image = filePath;

                    using (var fileStream = new FileStream(_appEnvironment.WebRootPath + filePath, FileMode.Create))
                    {
                        await productViewModel.File.CopyToAsync(fileStream);
                    }
                }
                await _products.EditProductAsync(currentProduct);
                return RedirectToAction(nameof(Dishes));
            }
            return View(productViewModel);
        }

        private object Dishes()
        {
            throw new NotImplementedException();
        }
    }
}
