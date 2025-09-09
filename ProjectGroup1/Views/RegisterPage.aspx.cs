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
    public partial class RegisterPage : System.Web.UI.Page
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

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            string email = EmailTextBox.Text;
            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;
            string confirm = ConfirmTextBox.Text;
            bool male = MaleRadioButton.Checked;
            bool female = FemaleRadioButton.Checked;
            DateTime dob = DOBCalendar.SelectedDate;

            ErrorLabel.ForeColor = System.Drawing.Color.Red;
            ErrorLabel.Text = UserController.validateRegisterandAddUser(email, username, password, confirm, male, female, dob);

            if (ErrorLabel.Text != "") return;

            Response.Redirect("LoginPage.aspx");
        }
    }
}