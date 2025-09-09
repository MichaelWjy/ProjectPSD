using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class CartFactory
    {
        public Cart createCart(int userid, int jewelid, int quantity)
        {
            return new Cart()
            {
                UserID = userid,
                JewelID = jewelid,
                Quantity = quantity,
            };

        }
    }
}