using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace shoemartwebapp
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void button_click(object sender, EventArgs e)
        {
           // Response.Write("hi");
        }
        static string connString = ConfigurationManager.ConnectionStrings["Shoemart"].ConnectionString;
        SqlConnection con = new SqlConnection(connString);
        protected void button1_click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlParameter p3 = new SqlParameter("@uname", SqlDbType.VarChar);
            cmd.Parameters.Add(p3).Value = Uname.Text;

            SqlParameter p6 = new SqlParameter("@cpwd", SqlDbType.VarChar);
            cmd.Parameters.Add(p6).Value = Pwd.Text;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            int a = Convert.ToInt32(ds.Tables[0].Rows.Count);
            if (a > 0)
            {
               Response.Write("Welcome Back " + Uname.Text);
               
            }


            else
            {
                Response.Write("Login Failed");
                con.Close();
            }
        }

    }
}
            
    
