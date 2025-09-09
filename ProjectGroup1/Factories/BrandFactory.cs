using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class BrandFactory
    {
        public MsBrand createBrand(string name, string country, string brandclass)
        {
            return new MsBrand()
            {
                BrandName = name,
                BrandCountry = country,
                BrandClass = brandclass
            };
        }
    }
}