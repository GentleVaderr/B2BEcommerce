using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICompanyService
    {
        List<Company> GetAll();
        Company? GetByID(int id);
        void Update(Company company);
        void Delete(Company company);
        void Add(Company company);
        Company? GetCompanyWithUsers(int companyId);
    }
}
