using Entities.Concrete;
using Business.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace WebAdmin.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // 1. KATEGORİ EKLEME EKRANI (GET)
        [HttpGet]
        public IActionResult Create(int catalogId)
        {
            var category = new Category { CatalogId = catalogId };
            var existingCategories = _categoryService.GetAll().Where(c => c.CatalogId == catalogId).ToList();
            ViewBag.ParentCategories = new SelectList(existingCategories, "Id", "Name");

            return View(category);
        }

        // 2. KATEGORİYİ VERİTABANINA KAYDETME (POST)
        [HttpPost]
        public IActionResult Create(Category category)
        {
            _categoryService.Add(category);
            return RedirectToAction("Manage", "Catalog", new { id = category.CatalogId });
        }

        //3. KATEGORİYİ SİLME
        public IActionResult Delete(int id)
        {
            var category = _categoryService.GetById(id);
            if (category != null)
            {
                int catalogId = category.CatalogId; 

                _categoryService.DeleteCategoryWithSubCategories(id);

                return RedirectToAction("Manage", "Catalog", new { id = catalogId });
            }

            return RedirectToAction("Index", "Catalog");
        }
    }
}