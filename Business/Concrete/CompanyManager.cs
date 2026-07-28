using Business.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CompanyManager : ICompanyService
    {
        private readonly ICompanyService _companyService;
        public CompanyManager(ICompanyService companyService)
        {
            _companyService = companyService;
        }
        public void Add(Company company)
        {
            _companyService.Add(company);
        }

        public void Delete(Company company)
        {
            _companyService.Delete(company);
        }

        public List<Company> GetAll()
        {
            return _companyService.GetAll();
        }

        public Company GetByID(int id)
        {
            return _companyService.GetByID(id);
        }

        public void Update(Company company)
        {
            _companyService.Update(company);
        }
    }
}
