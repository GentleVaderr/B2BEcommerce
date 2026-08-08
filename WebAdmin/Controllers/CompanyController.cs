using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAdmin.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        //Firma Listeleme
        public IActionResult Index()
        {
            var companies = _companyService.GetAll();
            return View(companies);
        }

        //Firma Ekleme Formu (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //Firma Ekleme (POST)
        [HttpPost]
        public IActionResult Create(Company company)
        {
            _companyService.Add(company);
            return RedirectToAction("Index");
        }

        //Firma Silme
        public IActionResult Delete(int id)
        {
            var company = _companyService.GetByID(id);
            if (company != null) 
            {
                _companyService.Delete(company);
            }
            return RedirectToAction("Index");
        }

        //Firma Detay ve Kullanıcılar
        public IActionResult Details(int id)
        {
            var company = _companyService.GetCompanyWithUsers(id);
            if (company == null)
            {
                return NotFound();
            }
            return View(company);
        }

    }
}
