using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class CartRepository
    {
        public Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public List<Cart> getAllDataFromUser(int userid)
        {
            return db.Carts.Where(x => x.UserID == userid).ToList();
        }

        public void addToCart(Cart cart)
        {
            db.Carts.Add(cart);
            db.SaveChanges();
        }

        public Cart getCartByUserIDandJewelID(int userid, int jewelid)
        {
            return db.Carts.Where(x => x.UserID == userid && x.JewelID == jewelid).FirstOrDefault();
        }

        public void removeCart(Cart cart)
        {
            db.Carts.Remove(cart);
            db.SaveChanges();
        }

        public void updateQuantity(Cart cart, int newQuantity)
        {
            cart.Quantity = newQuantity;
            db.SaveChanges();
        }

        public void removeAllData(List<Cart> carts)
        {
            db.Carts.RemoveRange(carts);
            db.SaveChanges();
        }
    }
}