using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class CategoryRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public List<string> getAllCategoryName()
        {
            return db.MsCategories.Select(x => x.CategoryName).ToList();
        }

        public MsCategory getCategoryByName(string categoryName)
        {
            return db.MsCategories.Where(x => x.CategoryName == categoryName).FirstOrDefault();
        }
    }
}