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
    public partial class CartPage : System.Web.UI.Page
    {

        private static int totalamount;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.Cookies["User"] != null)
            {
                HttpCookie cookie = Request.Cookies["User"];
                if (!int.TryParse(cookie["id"], out int id) || UserController.getUserByID(id) == null)
                {
                    Session.RemoveAll();
                    Session.Abandon();

                    cookie.Expires = DateTime.Now.AddDays(-30);
                    Response.Cookies.Add(cookie);
                }
                else
                {
                    Session["User"] = UserController.getUserByID(id);
                }
            }

            MsUser user = Session["User"] as MsUser;

            if (user == null || user.UserRole.Equals("Admin"))
            {
                Response.Redirect("HomePage.aspx");
            }

            int userid = user.UserID;

            if (CartController.checkEmpty(userid))
            {
                InfoLabel.Visible = true;
                PaymentDDL.Visible = false;
                CheckoutButton.Visible = false;
                ClearButton.Visible = false;
                TotalLabel.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                refreshgrid(userid);
                PaymentDDL.DataSource = new List<string>()
                {
                    "Select Payment Method","Visa", "Credit Card", "Cash", "Debit"
                };
                PaymentDDL.DataBind();
            }
        }
        protected void refreshgrid(int userid)
        {
            totalamount = 0;

            CartGridView.DataSource = CartController.getAllDataFromUser(userid);
            CartGridView.DataBind();

            TotalLabel.Text = "Total Price: $" + totalamount.ToString("N0");
        }


        protected void CartGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int price = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "MsJewel.JewelPrice"));
                int quantity = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Quantity"));


                TextBox quantitytb = (TextBox)e.Row.FindControl("QuantityTextBox");
                Label subtotal = (Label)e.Row.FindControl("SubtotalLabel");

                int totalprice = quantity*price;

                quantitytb.Text = quantity.ToString();
                subtotal.Text = "$" + (totalprice).ToString("N0");

                totalamount += totalprice;
            }
        }

        protected void UpdateButton_Command(object sender, CommandEventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            int userid = user.UserID;

            int jewelid = Convert.ToInt32(e.CommandArgument.ToString());


            GridViewRow row = (GridViewRow)((Button)sender).NamingContainer;
            TextBox quantity = (TextBox)row.FindControl("QuantityTextBox");

            if (!int.TryParse(quantity.Text, out int qty) || qty <= 0)
            {
                ErrorLabel.Text = "Quantity must be > 0";
                Cart cart = CartController.getCartbyUserandJewel(userid, jewelid);
                quantity.Text = cart.Quantity.ToString();
                refreshgrid(userid);
                return;
            }

            ErrorLabel.Text = "";
            CartController.updateQuantity(userid, jewelid, qty);
            refreshgrid(userid);
        }

        protected void DeleteButton_Command(object sender, CommandEventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            int userid = user.UserID;

            int jewelid = Convert.ToInt32(e.CommandArgument.ToString());


            CartController.deleteCart(userid, jewelid);
            refreshgrid(userid);
        }

        protected void CheckoutButton_Click(object sender, EventArgs e)
        {
            if (PaymentDDL.SelectedIndex == 0)
            {
                ErrorLabel.Text = "Please select payment method";
                return;
            }

            MsUser user = Session["User"] as MsUser;
            int userid = user.UserID;
            List<Cart> carts = CartController.getAllDataFromUser(userid);

            foreach (Cart c in carts)
            {
                TransactionController.insertTransaction(userid, DateTime.Now, PaymentDDL.SelectedValue, "Payment Pending");
                TransactionController.addTransactionDetail(TransactionController.getLastTransactionId(), c.JewelID, c.Quantity);
            }

            CartController.removeAllCart(userid);
            Response.Redirect("CartPage.aspx");

        }

        protected void ClearButton_Click(object sender, EventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            int userid = user.UserID;

            CartController.removeAllCart(userid);
            Response.Redirect("CartPage.aspx");
        }
    }
}