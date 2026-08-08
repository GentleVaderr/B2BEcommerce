using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFranework;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Concrete
{
    public class EfCategoryDal : EfEntityRepositoryBase<Category, AppDbContext>, ICategoryDal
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
        public void DeleteCategoryWithSubCategories(int categoryId)
        {
            using (var context = new AppDbContext()) 
            {
                RemoveCategoryTree(context, categoryId);

                context.SaveChanges();
            }
        }

        private void RemoveCategoryTree(AppDbContext context, int currentCategoryId)
        {
            var subCategories = context.Categories.Where(c => c.ParentId == currentCategoryId).ToList();

            foreach (var sub in subCategories)
            {
                RemoveCategoryTree(context, sub.Id);
            }

            var categoryToDelete = context.Categories.FirstOrDefault(c => c.Id == currentCategoryId);
            if (categoryToDelete != null)
            {
                context.Categories.Remove(categoryToDelete);
            }
        }
    }
}
