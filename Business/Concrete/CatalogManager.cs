using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CatalogManager : ICatalogService
    {
        private readonly ICatalogDal _catalogDal;
        public CatalogManager(ICatalogDal catalogDal)
        {
            _catalogDal = catalogDal;
        }
        public void Add(Catalog catalog)
        {
            _catalogDal.Add(catalog);
        }

        public void Delete(Catalog catalog)
        {
            _catalogDal.Delete(catalog);
        }

        public List<Catalog> GetAll()
        {
            return _catalogDal.GetAll();
        }

        public Catalog? GetById(int id)
        {
            return _catalogDal.Get(ct => ct.Id == id);
        }

        public void Update(Catalog catalog)
        {
            _catalogDal.Update(catalog);
        }
        public Catalog? GetCatalogWithDetails(int catalogId)
        {
            return _catalogDal.GetCatalogWithDetails(catalogId);
        }
        public void AddCompanyToCatalog(int catalogId, int companyId)
        {
            _catalogDal.AddCompanyToCatalog(catalogId, companyId);
        }
        public void RemoveCompanyFromCatalog(int catalogId, int companyId)
        {
            _catalogDal.RemoveCompanyFromCatalog(catalogId, companyId);
        }
    }
}
