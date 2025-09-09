using ProjectGroup1.Factories;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class BrandHandler
    {
        private static BrandFactory brandFactory = new BrandFactory();
        private static BrandRepository brandRepo = new BrandRepository();

        public static List<string> getAllBrandName()
        {
            return brandRepo.getAllBrandName();
        }
    }
}