using ProjectGroup1.Factories;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class CategoryHandler
    {
        private static CategoryRepository categoryRepo = new CategoryRepository();
        private static CategoryFactory categoryFactory = new CategoryFactory();


        public static List<string> getAllCategoryName()
        {
            return categoryRepo.getAllCategoryName();
        }
    }
}