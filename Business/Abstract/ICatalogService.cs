using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICatalogService
    {
        List<Catalog> GetAll();
        Catalog? GetById(int id);
        void Update(Catalog catalog);
        void Delete(Catalog catalog);
        void Add(Catalog catalog);
        Catalog? GetCatalogWithDetails(int catalogId);
        void AddCompanyToCatalog(int catalogId, int companyId);
        void RemoveCompanyFromCatalog(int catalogId, int companyId);
    }
}
