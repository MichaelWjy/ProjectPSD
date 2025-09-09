using ProjectGroup1.Controller;
using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectGroup1.Views
{
    public partial class DetailPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //kalau gak ada session atau id tidak ada
            if (Session["User"] == null || !int.TryParse(Request.QueryString["id"], out int id))
            {
                Response.Redirect("HomePage.aspx");
            }

            id = Convert.ToInt32(Request.QueryString["id"]);
            refreshGrid(id);


            //Kalau admin ga bisa buka Cart
            MsUser user = Session["User"] as MsUser;
            if (user.UserRole.Equals("Admin"))
            {
                CartButton.Visible = false;
            }
            else
            {
                EditButton.Visible = false;
                DeleteButton.Visible = false;
            }

        }
        protected void refreshGrid(int id)
        {
            DetailGridView.DataSource = new List<MsJewel>() { JewelController.getJewelById(id) };
            DetailGridView.DataBind();
        }

        protected void CartButton_Click(object sender, EventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            int userid = user.UserID;

            int jewelid = Convert.ToInt32(Request.QueryString["id"]);

            Cart cart = CartController.getCartbyUserandJewel(userid, jewelid);

            if (cart != null)
            {
                CartController.updateQuantity(userid, jewelid, cart.Quantity + 1);
            }
            else
            {
                CartController.addToCart(userid, jewelid, 1);
                
            }

            InfoLabel.Text = "Item added to cart";
        }

        protected void EditButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("UpdateJewel.aspx?id=" + Request.QueryString["id"]);
        }

        protected void DeleteButton_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request.QueryString["id"]);
            JewelController.deleteJewel(id);
            Response.Redirect("HomePage.aspx");
        }
    }
}