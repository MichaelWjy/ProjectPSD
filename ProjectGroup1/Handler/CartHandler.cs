using ProjectGroup1.Factories;
using ProjectGroup1.Models;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class CartHandler
    {
        private static CartRepository cartrepo = new CartRepository();
        private static CartFactory cartfactory = new CartFactory();

        public static void addToCart(int userid, int jewelid, int quantity)
        {
            cartrepo.addToCart(cartfactory.createCart(userid, jewelid, quantity));
        }

        public static List<Cart> getAllData(int userid)
        {
            return cartrepo.getAllDataFromUser(userid);
        }

        public static void deleteCart(int userid, int jewelid)
        {
            Cart cart = cartrepo.getCartByUserIDandJewelID(userid, jewelid);
            cartrepo.removeCart(cart);
        }

        public static Cart getCartbyUserandJewel(int userid, int jewelid)
        {
            return cartrepo.getCartByUserIDandJewelID(userid, jewelid);
        }

        public static void updateQuantity(int userid, int jewelid, int quantity)
        {
            Cart cart = cartrepo.getCartByUserIDandJewelID(userid, jewelid);
            cartrepo.updateQuantity(cart, quantity);
        }

        public static void removeAllData(int userid)
        {
            List<Cart> carts = cartrepo.getAllDataFromUser(userid);
            cartrepo.removeAllData(carts);
        }
    }
}