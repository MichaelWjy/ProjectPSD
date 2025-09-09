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
    public partial class ProfilePage : System.Web.UI.Page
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

            if (user == null)
            {
                Response.Redirect("HomePage.aspx");
            }

            if (!IsPostBack)
            {
                WelcomeLabel.Text += user.UserName;
                EmailLabel.Text += user.UserEmail;
                GenderLabel.Text += user.UserGender;
                RoleLabel.Text += user.UserRole;
            }


        }

        protected void ChangePassLinkButton_Click(object sender, EventArgs e)
        {
            OldLabel.Visible = true;
            OldTextBox.Visible = true;

            NewLabel.Visible = true;
            NewTextBox.Visible = true;

            ConfirmLabel.Visible = true;
            ConfirmTextBox.Visible = true;

            ChangeButton.Visible = true;
        }

        protected void ChangeButton_Click(object sender, EventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            string oldpass = OldTextBox.Text;
            string newpass = NewTextBox.Text;
            string confirm = ConfirmTextBox.Text;

            ErrorLabel.Text = UserController.validateChangePassword(user.UserID, oldpass, newpass, confirm);


            if(ErrorLabel.Text.Equals("Change password succesfull"))
            {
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

            }
        }
    }
}