using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class JewelRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public List<MsJewel> getAllJewel()
        {
            return db.MsJewels.ToList();
        }

        public MsJewel getJewelById(int id)
        {
            return db.MsJewels.Find(id);
        }

        public void addJewel(MsJewel jewel)
        {
            db.MsJewels.Add(jewel);
            db.SaveChanges();
        }

        public void deleteJewel(MsJewel jewel)
        {
            db.MsJewels.Remove(jewel);
            db.SaveChanges();
        }

        public void updateJewel(MsJewel jewel, int brandid, int categoryid, string name, int price, int year)
        {
            jewel.JewelName = name;
            jewel.BrandID = brandid;
            jewel.CategoryID = categoryid;
            jewel.JewelReleaseYear = year;
            jewel.JewelPrice = price;

            db.SaveChanges();
        }
    }
}