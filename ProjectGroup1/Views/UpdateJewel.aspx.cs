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
    public partial class UpdateJewel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            MsUser user = Session["User"] as MsUser;
            if (!int.TryParse(Request.QueryString["id"], out int id) || user == null || !user.UserRole.Equals("Admin"))
            {
                Response.Redirect("DetailPage.aspx");
            }


            MsJewel jewel = JewelController.getJewelById(id);

            if (!IsPostBack)
            {
                JewelNameTextBox.Text = jewel.JewelName;
                CategoryDDL.DataSource = CategoryController.getAllCategoryName();
                CategoryDDL.DataBind();


                BrandDDL.DataSource = BrandController.getAllBrandName();
                BrandDDL.DataBind();

                CategoryDDL.SelectedIndex = jewel.CategoryID - 1;
                BrandDDL.SelectedIndex = jewel.BrandID - 1;


                PriceTextBox.Text = jewel.JewelPrice.ToString();
                YearTextBox.Text = jewel.JewelReleaseYear.ToString();
            }

        }

        protected void UpdateJewelButton_Click(object sender, EventArgs e)
        {
            string name = JewelNameTextBox.Text;
            string category = CategoryDDL.SelectedValue;
            string brand = BrandDDL.SelectedValue;
            string price = PriceTextBox.Text;
            string year = YearTextBox.Text;

            Errorlbl.Text = JewelController.validateJewel(name, price, year);

            if (!Errorlbl.Text.Equals("Succesfull!")) return;

            JewelController.updateJewel(Convert.ToInt32(Request.QueryString["id"]), name, category, brand, Convert.ToInt32(price), Convert.ToInt32(year));

            Response.Redirect("HomePage.aspx");
        }
    }
}