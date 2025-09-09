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
    public partial class AddJewelPage : System.Web.UI.Page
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


            if (!IsPostBack)
            {
                CategoryDDL.DataSource = CategoryController.getAllCategoryName();
                CategoryDDL.DataBind();

                BrandDDL.DataSource = BrandController.getAllBrandName();
                BrandDDL.DataBind();
            }

        }

        protected void AddJewelButton_Click(object sender, EventArgs e)
        {
            string name = JewelNameTextBox.Text;
            string category = CategoryDDL.SelectedValue;
            string brand = BrandDDL.SelectedValue;
            string price = PriceTextBox.Text;
            string year = YearTextBox.Text;

            Errorlbl.Text = JewelController.validateJewel(name, price, year);


            if (!Errorlbl.Text.Equals("Succesfull!")) return;

            JewelController.addJewel(name, category, brand, Convert.ToInt32(price), Convert.ToInt32(year));

        }

        protected void CancelButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("HomePage.aspx");
        }
    }
}