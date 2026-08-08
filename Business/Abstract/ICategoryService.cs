using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface ICategoryService
    {
        List<Category> GetAll();
        Category? GetById(int id);
        void Update(Category category);
        void Delete(Category category);
        void Add(Category category);
        void DeleteCategoryWithSubCategories(int categoryId);

    }
}
