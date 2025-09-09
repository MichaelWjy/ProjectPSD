using ProjectGroup1.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Controller
{
    public class CategoryController
    {
        public static List<string> getAllCategoryName()
        {
            return CategoryHandler.getAllCategoryName();
        }
    }
}