using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace shoemartwebapp
{
    public partial class Searchshoe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        static string connString = ConfigurationManager.ConnectionStrings["Shoemart"].ConnectionString;
        SqlConnection con = new SqlConnection(connString);
        protected void button1_click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand cmd = new SqlCommand("sp_searchshoe", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter p1 = new SqlParameter("@shoename", SqlDbType.VarChar);
            cmd.Parameters.Add(p1).Value = Shoename.Text;

            SqlDataAdapter SD = new SqlDataAdapter(cmd);
            DataSet DS = new DataSet();
            SD.Fill(DS);
            GridView2.DataSource = DS.Tables[0];
            GridView2.DataBind();
            con.Close();

        }
    }
}