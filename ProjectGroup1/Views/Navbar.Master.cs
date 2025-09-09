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
    public partial class Navbar : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            HomePageLB.Visible = true;
            refreshnavbar();
        }

        protected void refreshnavbar()
        {
            MsUser user = Session["User"] as MsUser;

            if (user == null)
            {
                LoginLB.Visible = true;
                RegisterLB.Visible = true;
            }
            else if (user.UserRole.Equals("Customer"))
            {
                CartLB.Visible = true;
                MyOrdersLB.Visible = true;
                ProfileLB.Visible = true;
                LogOutLB.Visible = true;
            }
            else
            {
                AddJewelLB.Visible = true;
                ReportsLB.Visible = true;
                HandleOrderLB.Visible = true;
                ProfileLB.Visible= true;
                LogOutLB.Visible= true;
            }
        }

        protected void HomePageLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomePage.aspx");

        }

        protected void LoginLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("LoginPage.aspx");
        }

        protected void RegisterLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("RegisterPage.aspx");

        }

        protected void CartLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("CartPage.aspx");

        }

        protected void MyOrdersLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyOrdersPage.aspx");
        }

        protected void AddJewelLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddJewelPage.aspx");

        }

        protected void ReportsLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReportPage.aspx");
        }

        protected void HandleOrderLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("HandleOrdersPage.aspx");

        }

        protected void ProfileLB_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProfilePage.aspx");

        }

        protected void LogOutLB_Click(object sender, EventArgs e)
        {

            MsUser user = Session["User"] as MsUser;

            if (user.UserRole.Equals("Customer"))
            {
                CartLB.Visible = false;
                MyOrdersLB.Visible = false;
            }
            else
            {
                AddJewelLB.Visible = false;
                ReportsLB.Visible = false;
                HandleOrderLB.Visible = false;
            }

            LoginLB.Visible = true;
            RegisterLB.Visible = true;

            ProfileLB.Visible = false;
            LogOutLB.Visible = false;

            //Hapus session
            Session.Clear();
            Session.Abandon();


            //hapus cookie
            if (Request.Cookies["User"] != null)
            {
                HttpCookie cookie = Request.Cookies["User"];
                cookie.Expires = DateTime.Now.AddDays(-30);
                Response.Cookies.Add(cookie);
            }

            Response.Redirect("HomePage.aspx");

        }
    }
}