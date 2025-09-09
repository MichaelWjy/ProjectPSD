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
    public partial class TransactionDetailPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            if (!int.TryParse(Request.QueryString["id"], out int transactionid) || Session["User"] == null || !user.UserRole.Equals("Customer"))
            {
                Response.Redirect("MyOrdersPage.aspx");
            }

            TransactionDetail td = TransactionController.gettransactiondetail(transactionid);

            IDLabel.Text += td.TransactionID.ToString();
            JewelLabel.Text += td.JewelID.ToString();
            QuantityLabel.Text += td.Quantity.ToString();
            
        }
    }
}