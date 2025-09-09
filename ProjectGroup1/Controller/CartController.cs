using ProjectGroup1.Handler;
using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Controller
{
    public class CartController
    {
        public static void addToCart(int userid, int jewelid, int quantity)
        {
            CartHandler.addToCart(userid, jewelid, quantity);
        }

        public static List<Cart> getAllDataFromUser(int userid)
        {
            return CartHandler.getAllData(userid);
        }

        public static void deleteCart(int userid, int jewelid)
        {
            CartHandler.deleteCart(userid, jewelid);
        }

        public static Cart getCartbyUserandJewel(int userid, int jewelid)
        {
            return CartHandler.getCartbyUserandJewel(userid, jewelid);
        }

        public static void updateQuantity(int userid, int jewelid, int quantity)
        {
            CartHandler.updateQuantity(userid, jewelid, quantity);
        }

        public static bool checkEmpty(int userid)
        {
            List<Cart> carts = getAllDataFromUser(userid);

            if (!carts.Any())
            {
                return true;
            }

            return false;

        }

        public static void removeAllCart(int userid)
        {
            CartHandler.removeAllData(userid);
        }
    }
}