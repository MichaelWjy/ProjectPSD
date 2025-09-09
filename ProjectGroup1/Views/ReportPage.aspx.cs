using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;
using ProjectGroup1.Controller;
using ProjectGroup1.Datasets;
using ProjectGroup1.Models;
using ProjectGroup1.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProjectGroup1.Views
{
    public partial class ReportPage : System.Web.UI.Page
    {

        private int grandtotal;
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


            grandtotal = 0;

            CrystalReport reports = new CrystalReport();
            CrystalReportViewer.ReportSource = reports;

            DataSet1 ds = getAllTransaction(TransactionController.getFinishedTransaction());
            reports.SetDataSource(ds);

            reports.SetParameterValue("GrandTotal", grandtotal.ToString("N0"));
        }

        public DataSet1 getAllTransaction(List<TransactionHeader> transactions)
        {
            DataSet1 ds = new DataSet1();
            var th = ds.Transaction;
            var td = ds.Transaction_Detail;

            foreach (TransactionHeader tr in transactions)
            {
                var row = th.NewRow();

                row["Transaction ID"] = tr.TransactionID;
                row["Buyer"] = tr.MsUser.UserName;
                row["Transaction Date"] = tr.TransactionDate;
                row["Payment Method"] = tr.PaymentMethod;

                th.Rows.Add(row);

                TransactionDetail tdl = TransactionController.gettransactiondetail(tr.TransactionID);

                var sub = td.NewRow();
                sub["Transaction ID"] = tdl.TransactionID;
                sub["Jewel Name"] = tdl.MsJewel.JewelName;

                int qty = tdl.Quantity;
                int price = tdl.MsJewel.JewelPrice;
                int subtotal = qty*price;

                sub["Quantity"] = qty;
                sub["Price"] = price;
                sub["Subtotal"] = subtotal;

                td.Rows.Add(sub);

                grandtotal+=subtotal;
            }

            

            return ds;
        }
    }
}