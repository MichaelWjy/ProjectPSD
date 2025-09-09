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
    public partial class HandleOrdersPage : System.Web.UI.Page
    {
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
            if (user == null || !user.UserRole.Equals("Admin"))
            {
                Response.Redirect("HomePage.aspx");
            }

            if (!TransactionController.getUnfinishedTransaction().Any())
            {
                InfoLabel.Visible = true;
                return;
            }

            if (!IsPostBack)
            {
                refreshgrid();
            }

        }

        protected void refreshgrid()
        {
            TransactionGridView.DataSource = TransactionController.getUnfinishedTransaction();
            TransactionGridView.DataBind();
        }


        protected void TransactionGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = DataBinder.Eval(e.Row.DataItem, "TransactionStatus").ToString();


                if (status.Equals("Payment Pending"))
                {
                    Button ConfirmPaymentButton = (Button)e.Row.FindControl("ConfirmPaymentButton");
                    ConfirmPaymentButton.Visible = true;
                }
                else if (status.Equals("Shipment Pending"))
                {
                    Button ShipPackageButton = (Button)e.Row.FindControl("ShipPackageButton");
                    ShipPackageButton.Visible = true;
                }
                else
                {
                    Label WaitingLabel = (Label)e.Row.FindControl("WaitingLabel");
                    WaitingLabel.Text = "Waiting for user confirmation…";
                }

            }

        }

        protected void ShipPackageButton_Command(object sender, CommandEventArgs e)
        {
            TransactionController.changeStatus(Convert.ToInt32(e.CommandArgument.ToString()), "Arrived");
            refreshgrid();
        }

        protected void ConfirmPaymentButton_Command(object sender, CommandEventArgs e)
        {
            TransactionController.changeStatus(Convert.ToInt32(e.CommandArgument.ToString()), "Shipment Pending");
            refreshgrid();
        }
    }
}