using ProjectGroup1.Handler;
using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Controller
{
    public class JewelController
    {
        public static List<MsJewel> getAllJewels()
        {
            return JewelHandler.getAllJewels();
        }

        public static string generateText()
        {
            if (JewelHandler.getAllJewels() == null)
            {
                return "There is no data...";
            }

            return "";
        }

        public static MsJewel getJewelById(int id)
        {
            return JewelHandler.getJewelByID(id);
        }

        public static void deleteJewel(int id)
        {
            JewelHandler.deleteJewel(id);
        }

        public static string validateJewel(string name, string price, string year)
        {
            if (name.Length < 3 || name.Length > 25)
            {
                return "Name must be 3 - 25 characters";
            }

            if (!int.TryParse(price, out int harga))
            {
                return "Please insert price";
            }
            if (harga <= 25)
            {
                return "Price must > 25";
            }

            if (!int.TryParse(year, out int tahun))
            {
                return "Please insert release year";
            }
            if (tahun >= DateTime.Now.Year)
            {
                return "Release year must < current year";
            }

            return "Succesfull!";
        }

        public static void addJewel(string name, string category, string brand, int harga, int year)
        {
            JewelHandler.addJewel(name, category, brand, harga, year);
        }

        public static void updateJewel(int id, string name, string category, string brand, int harga, int year)
        {
            JewelHandler.updateJewel(id, name, category, brand, harga, year);
        }
    }
}