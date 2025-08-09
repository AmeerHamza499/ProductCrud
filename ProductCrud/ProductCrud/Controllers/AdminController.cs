using Microsoft.AspNetCore.Mvc;
using ProductCrud.Services;

namespace ProductCrud.Controllers
{
    public class AdminController : Controller
    {
        private readonly DatabaseInitializer _databaseInitializer;
        private readonly CategoryRepository _categoryRepository;

        public AdminController(DatabaseInitializer databaseInitializer, CategoryRepository categoryRepository)
        {
            _databaseInitializer = databaseInitializer;
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> InitializeDatabase()
        {
            try
            {
                await _databaseInitializer.InitializeDatabaseAsync();
                TempData["SuccessMessage"] = "Database initialized successfully! Categories have been created.";
                return RedirectToAction("Index", "Products");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error initializing database: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckCategories()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();
                ViewBag.Categories = categories;
                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error checking categories: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
