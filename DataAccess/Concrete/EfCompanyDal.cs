using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFranework;
using Entities.Concrete;
using Entities.Concrete.FrontEnd;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Concrete
{
    public class EfCompanyDal : EfEntityRepositoryBase<Company, AppDbContext>, ICompanyDal
    {
        public Company? GetCompanyWithUsers(int companyId) 
        {
            using (var context = new AppDbContext())
            {
                return context.Companies
                    .Include(c => c.Users)
                    .FirstOrDefault(c => c.Id == companyId);
            }
        }
    }
}
