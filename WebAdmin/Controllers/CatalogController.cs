using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebAdmin.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ICatalogService _catalogService;
        private readonly ICompanyService _companyService; 

        public CatalogController(ICatalogService catalogService, ICompanyService companyService)
        {
            _catalogService = catalogService;
            _companyService = companyService;
        }

        // 1. KATALOGLARI LİSTELE
        public IActionResult Index()
        {
            var catalogs = _catalogService.GetAll();
            return View(catalogs);
        }

        // 2. YENİ KATALOG EKLE (GET & POST)
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Catalog catalog)
        {
            _catalogService.Add(catalog);
            return RedirectToAction("Index");
        }

        // 3. KATALOG YÖNETİM PANELİ (Kategoriler ve Yetkili Firmalar)
        public IActionResult Manage(int id)
        {
            var catalog = _catalogService.GetCatalogWithDetails(id);
            if (catalog == null) return NotFound();

            ViewBag.Companies = new SelectList(_companyService.GetAll(), "Id", "Name");

            return View(catalog);
        }

        // 4. KATALOĞA FİRMA YETKİSİ EKLEME (Many-to-Many Assignment)
        [HttpPost]
        public IActionResult AssignCompany(int catalogId, int companyId)
        {
            // Eski karmaşık kodları sildik, işlemi doğrudan tek bir context içinde yapan servise devrettik
            _catalogService.AddCompanyToCatalog(catalogId, companyId);

            return RedirectToAction("Manage", new { id = catalogId });
        }

        //5. KATALOĞA FİRMA YETKİSİ KALDIRMA
        public IActionResult RemoveCompany(int catalogId, int companyId)
        {
            _catalogService.RemoveCompanyFromCatalog(catalogId, companyId);
            return RedirectToAction("Manage", new { id = catalogId });
        }
    }
}
