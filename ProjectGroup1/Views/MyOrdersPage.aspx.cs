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
    public partial class MyOrdersPage : System.Web.UI.Page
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

            if(user == null || user.UserRole.Equals("Admin"))
            {
                Response.Redirect("HomePage.aspx");
            }

            int userid = user.UserID;

            if(!TransactionController.getAllTransaction(userid).Any())
            {
                InfoLabel.Visible = true;
                return;
            }

            if(!IsPostBack)
            {
                refreshgrid(userid);
            }
        }

        protected void refreshgrid(int userid)
        {
            TransactionGridView.DataSource = TransactionController.getAllTransaction(userid);
            TransactionGridView.DataBind();
        }

        protected void ViewDetailButton_Command(object sender, CommandEventArgs e)
        {
            Response.Redirect("TransactionDetailPage.aspx?id=" + e.CommandArgument.ToString());
        }

        protected void TransactionGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = DataBinder.Eval(e.Row.DataItem, "TransactionStatus").ToString();

                if (status.Equals("Arrived"))
                {
                    Button confirm = (Button)e.Row.FindControl("ConfirmButton");
                    Button reject = (Button)e.Row.FindControl("RejectButton");

                    confirm.Visible = true;
                    reject.Visible = true;
                }

            }
        }

        protected void ConfirmButton_Command(object sender, CommandEventArgs e)
        {
            int transactionid = Convert.ToInt32(e.CommandArgument.ToString());
            TransactionController.changeStatus(transactionid, "Done");
            Response.Redirect("MyOrdersPage.aspx");

        }

        protected void RejectButton_Command(object sender, CommandEventArgs e)
        {
            int transactionid = Convert.ToInt32(e.CommandArgument.ToString());

            TransactionController.changeStatus(transactionid, "Rejected");
            Response.Redirect("MyOrdersPage.aspx");
        }
    }
}