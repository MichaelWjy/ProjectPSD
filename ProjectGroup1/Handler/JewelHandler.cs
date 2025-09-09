using ProjectGroup1.Factories;
using ProjectGroup1.Models;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class JewelHandler
    {
        private static JewelRepository jewelRepo = new JewelRepository();
        private static JewelFactory jewelFactory = new JewelFactory();

        private static BrandRepository brandRepo = new BrandRepository();
        private static CategoryRepository categoryRepo = new CategoryRepository();

        public static List<MsJewel> getAllJewels()
        {
            return jewelRepo.getAllJewel();
        }

        public static MsJewel getJewelByID(int id)
        {
            return jewelRepo.getJewelById(id);
        }

        public static void addJewel(string name, string category, string brand, int price, int year)
        {
            int brandid = brandRepo.getBrandByName(brand).BrandId;
            int categoryid = categoryRepo.getCategoryByName(category).CategoryId;

            jewelRepo.addJewel(jewelFactory.createJewel(brandid, categoryid, name, price, year));
        }

        public static void deleteJewel(int id)
        {
            jewelRepo.deleteJewel(jewelRepo.getJewelById(id));
        }

        public static void updateJewel(int id, string name, string category, string brand, int price, int year)
        {
            int brandid = brandRepo.getBrandByName(brand).BrandId;
            int categoryid = categoryRepo.getCategoryByName(category).CategoryId;

            jewelRepo.updateJewel(jewelRepo.getJewelById(id), brandid, categoryid, name, price, year);
        }
    }
}