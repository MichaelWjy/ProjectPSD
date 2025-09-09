using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class CategoryFactory
    {
        public MsCategory createCategory(string name)
        {
            return new MsCategory()
            {
                CategoryName = name,
            };

        }
    }
}