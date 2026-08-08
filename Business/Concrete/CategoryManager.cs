using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;
        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }
        public void Add(Category category)
        {
            _categoryDal.Add(category);
        }

        public void Delete(Category category)
        {
            _categoryDal?.Delete(category);
        }

        public List<Category> GetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category? GetById(int id)
        {
            return _categoryDal.Get(ct => ct.Id == id);
        }

        public void Update(Category category)
        {
            _categoryDal.Update(category);
        }
        public void DeleteCategoryWithSubCategories(int categoryId)
        {
            _categoryDal.DeleteCategoryWithSubCategories(categoryId);
        }
    }
}
