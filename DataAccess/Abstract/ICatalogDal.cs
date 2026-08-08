using Core.DataAccess;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Abstract
{
    public interface ICatalogDal : IEntityRepository<Catalog>
    {
        Catalog? GetCatalogWithDetails(int catalogId);
        void AddCompanyToCatalog(int catalogId, int companyId);
        void RemoveCompanyFromCatalog(int catalogId, int companyId);
    }
}
