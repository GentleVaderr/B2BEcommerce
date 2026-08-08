using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CompanyManager : ICompanyService
    {
        private readonly ICompanyDal _companyDal;
        public CompanyManager(ICompanyDal companyDal)
        {
            _companyDal = companyDal;
        }
        public void Add(Company company)
        {
            _companyDal.Add(company);
        }

        public void Delete(Company company)
        {
            _companyDal.Delete(company);
        }

        public List<Company> GetAll()
        {
            return _companyDal.GetAll();
        }

        public Company? GetByID(int id)
        {
            return _companyDal.Get(cp => cp.Id == id);
        }

        public void Update(Company company)
        {
            _companyDal.Update(company);
        }
        public Company? GetCompanyWithUsers(int companyId)
        {
            return _companyDal.GetCompanyWithUsers(companyId);
        }
    }
}
