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
    public class EfCatalogDal : EfEntityRepositoryBase<Catalog, AppDbContext>, ICatalogDal
    {
        public Catalog? GetCatalogWithDetails(int catalogId)
        {
            using (var context = new AppDbContext()) 
            {
                return context.Catalogs
                              .Include(c => c.Categories) 
                              .Include(c => c.Companies)  
                              .FirstOrDefault(c => c.Id == catalogId);
            }
        }

        public void AddCompanyToCatalog(int catalogId, int companyId)
        {
            using (var context = new AppDbContext()) 
            {
                
                var catalog = context.Catalogs
                                     .Include(c => c.Companies)
                                     .FirstOrDefault(c => c.Id == catalogId);

                var company = context.Companies.FirstOrDefault(c => c.Id == companyId);

                if (catalog != null && company != null && !catalog.Companies.Any(c => c.Id == companyId))
                {
                    catalog.Companies.Add(company);
                    context.SaveChanges(); 
                }
            }
        }
        public void RemoveCompanyFromCatalog(int catalogId, int companyId)
        {
            using (var context = new AppDbContext())
            {
                var catalog = context.Catalogs
                                     .Include(c => c.Companies)
                                     .FirstOrDefault(c => c.Id == catalogId);

                if (catalog != null)
                {
                    var companyToRemove = catalog.Companies.FirstOrDefault(c => c.Id == companyId);

                    if (companyToRemove != null)
                    {
                        catalog.Companies.Remove(companyToRemove);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
