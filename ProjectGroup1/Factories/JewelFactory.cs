using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class JewelFactory
    {
        public MsJewel createJewel(int brandid, int categoryid, string name, int price, int year)
        {
            return new MsJewel()
            {
                BrandID = brandid,
                CategoryID = categoryid,
                JewelName = name,
                JewelPrice = price,
                JewelReleaseYear = year
            };

        }
    }
}