using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class BrandRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public List<string> getAllBrandName()
        {
            return db.MsBrands.Select(x => x.BrandName).ToList();
        }

        public MsBrand getBrandByName(string name)
        {
            return db.MsBrands.Where(x => x.BrandName.Equals(name)).FirstOrDefault();
        }
    }
}