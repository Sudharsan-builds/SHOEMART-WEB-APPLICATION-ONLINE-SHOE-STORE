using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using GSF.Net.Smtp;
using System.Reflection;

namespace shoemartwebapp
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        static string connString = ConfigurationManager.ConnectionStrings["Shoemart"].ConnectionString;
        SqlConnection con = new SqlConnection(connString);
        protected void button1_click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("sp_insertshoe", con);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p1 = new SqlParameter("@shoename", SqlDbType.VarChar);

            cmd.Parameters.Add(p1).Value = Shoename.Text.Trim();

            SqlParameter p4 = new SqlParameter("@cost", SqlDbType.Int);

            cmd.Parameters.Add(p4).Value = Cost.Text.Trim();

            SqlParameter p5 = new SqlParameter("@quantity", SqlDbType.Int);

            cmd.Parameters.Add(p5).Value = Quantity.Text.Trim();

          
            int a = cmd.ExecuteNonQuery();
            if (a > 0)
            {
                Response.Write("Data Inserted Successfully");

            }
            else
            {
                Response.Write(" Failed");
                con.Close();
            }
        }
    }
}