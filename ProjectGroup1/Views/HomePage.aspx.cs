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
    public partial class HomePage : System.Web.UI.Page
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
                MsUser user = Session["User"] as MsUser;
                WelcomeLabel.Text += user.UserName;
                WelcomeLabel.Visible = true;
            }

            InfoLabel.Text = JewelController.generateText();
            refreshGrid();

        }

        public void refreshGrid()
        {
            JewelGridView.DataSource = JewelController.getAllJewels();
            JewelGridView.DataBind();
        }

        protected void DetailsLinkButton_Command(object sender, CommandEventArgs e)
        {
            int.TryParse(e.CommandArgument.ToString(), out int id);
            Response.Redirect("DetailPage.aspx?id=" + id);
        }
    }
}