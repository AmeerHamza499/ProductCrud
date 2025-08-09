using Microsoft.AspNetCore.Mvc;
using ProductCrud.Models.ViewModels;
using ProductCrud.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ProductCrud.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: /products
        public async Task<IActionResult> Index(string? searchTerm, int? categoryFilter, int page = 1)
        {
            try
            {
                var viewModel = await _productService.GetProductsAsync(searchTerm, categoryFilter, page);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading products. Please try again.";
                return View(new ProductListViewModel());
            }
        }

        // GET: /products/add (Popup modal)
        public async Task<IActionResult> Add()
        {
            try
            {
                var categories = await _productService.GetAllCategoriesAsync();
                var viewModel = new ProductViewModel
                {
                    Categories = categories
                };
                return PartialView("_AddProductModal", viewModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while loading the form." });
            }
        }

        // POST: /products/add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductViewModel productViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categories = await _productService.GetAllCategoriesAsync();
                    productViewModel.Categories = categories;
                    return PartialView("_AddProductModal", productViewModel);
                }

                // Check if SKU is unique
                if (!await _productService.IsSkuUniqueAsync(productViewModel.SKU))
                {
                    ModelState.AddModelError("SKU", "SKU must be unique.");
                    var categories = await _productService.GetAllCategoriesAsync();
                    productViewModel.Categories = categories;
                    return PartialView("_AddProductModal", productViewModel);
                }

                var success = await _productService.CreateProductAsync(productViewModel);
                if (success)
                {
                    return Json(new { success = true, message = "Product created successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to create product. Please try again." });
                }
            }
            catch (ArgumentException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while creating the product." });
            }
        }

        // GET: /products/edit/:id
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(product);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading the product.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /products/edit/:id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel productViewModel)
        {
            try
            {
                if (id != productViewModel.Id)
                {
                    TempData["ErrorMessage"] = "Invalid product ID.";
                    return RedirectToAction(nameof(Index));
                }

                if (!ModelState.IsValid)
                {
                    var categories = await _productService.GetAllCategoriesAsync();
                    productViewModel.Categories = categories;
                    return View(productViewModel);
                }

                // Check if SKU is unique (excluding current product)
                if (!await _productService.IsSkuUniqueAsync(productViewModel.SKU, productViewModel.Id))
                {
                    ModelState.AddModelError("SKU", "SKU must be unique.");
                    var categories = await _productService.GetAllCategoriesAsync();
                    productViewModel.Categories = categories;
                    return View(productViewModel);
                }

                var success = await _productService.UpdateProductAsync(productViewModel);
                if (success)
                {
                    TempData["SuccessMessage"] = "Product updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update product. Please try again.";
                    var categories = await _productService.GetAllCategoriesAsync();
                    productViewModel.Categories = categories;
                    return View(productViewModel);
                }
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                var categories = await _productService.GetAllCategoriesAsync();
                productViewModel.Categories = categories;
                return View(productViewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while updating the product.";
                var categories = await _productService.GetAllCategoriesAsync();
                productViewModel.Categories = categories;
                return View(productViewModel);
            }
        }

        // POST: /products/delete/:id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _productService.DeleteProductAsync(id);
                if (success)
                {
                    return Json(new { success = true, message = "Product deleted successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete product. Please try again." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while deleting the product." });
            }
        }

        // GET: /products/check-sku
        [HttpGet]
        public async Task<IActionResult> CheckSku(string sku, int excludeId = 0)
        {
            try
            {
                var isUnique = await _productService.IsSkuUniqueAsync(sku, excludeId);
                return Json(new { isUnique });
            }
            catch
            {
                return Json(new { isUnique = false });
            }
        }
    }
} 