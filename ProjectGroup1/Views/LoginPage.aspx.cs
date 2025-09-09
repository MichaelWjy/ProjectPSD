using ProjectGroup1.Controller;
using ProjectGroup1.Handler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectGroup1.Views
{
    public partial class LoginPage : System.Web.UI.Page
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

            if (Session["User"] != null)
            {
                Response.Redirect("HomePage.aspx");
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            string email = EmailTextBox.Text;
            string password = PasswordTextBox.Text;
            bool rememberme = RememberMeCheckBox.Checked;

            ErrorLabel.ForeColor = System.Drawing.Color.Red;
            ErrorLabel.Text = UserController.validateEmailandPassword(email, password);

            if (!ErrorLabel.Text.Equals("")) return;

            Session["User"] = UserController.getUserbyEmail(email);

            //bikin cookie
            if (rememberme)
            {
                HttpCookie cookie = new HttpCookie("User");
                cookie["id"] = UserController.getUserbyEmail(email).UserID.ToString();
                cookie.Expires = DateTime.Now.AddDays(30);
                Response.Cookies.Add(cookie);
            }

            Response.Redirect("HomePage.aspx");

        }

        protected void RegisterLinkButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("RegisterPage.aspx");
        }
    }
}