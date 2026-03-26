using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace shoemartwebapp
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public bool IsEmailvalid(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            Regex r = new Regex(pattern);
            return r.IsMatch(email);
        }
        protected void button1_click(object sender, EventArgs e)
        {
            try

            {



                if (Uname.Text.Trim() != "" && Email.Text.Trim() != "" && Mobile.Text.Trim() != "" &&
                   Pwd.Text.Trim() != "" && CPwd.Text.Trim() != "")

                {

                    string emailaddress = (Email.Text);

                    bool Isvalid = IsEmailvalid(emailaddress);

                    if (Isvalid)

                    {



                        if (Pwd.Text.Trim().Length >= 8)

                        {

                            if (Pwd.Text.Trim() == CPwd.Text.Trim())

                            {

                                string connString = ConfigurationManager.ConnectionStrings["Shoemart"].ConnectionString;
                                SqlConnection con = new SqlConnection(connString);

                                con.Open();

                                SqlCommand cmd = new SqlCommand("sp_user_tbl", con);

                                cmd.CommandType = CommandType.StoredProcedure;

                                SqlParameter p1 = new SqlParameter("@uname", SqlDbType.VarChar);

                                cmd.Parameters.Add(p1).Value = Uname.Text.Trim();

                                SqlParameter p4 = new SqlParameter("@email", SqlDbType.VarChar);

                                cmd.Parameters.Add(p4).Value = Email.Text.Trim();

                                SqlParameter p5 = new SqlParameter("@mob", SqlDbType.VarChar);

                                cmd.Parameters.Add(p5).Value = Mobile.Text.Trim();

                                SqlParameter p2 = new SqlParameter("@spwd", SqlDbType.VarChar);

                                cmd.Parameters.Add(p2).Value = Pwd.Text.Trim();

                                SqlParameter p3 = new SqlParameter("@cpwd", SqlDbType.VarChar);

                                cmd.Parameters.Add(p3).Value = CPwd.Text.Trim();
                                int a = cmd.ExecuteNonQuery();
                                if (a > 0)
                                {
                                    Response.Write("Registered Successfully");
                                   
                                }
                                else
                                {
                                    Response.Write("Registration Failed");
                                    con.Close();
                                }
                            }
                            else
                            {
                                Response.Write("Missmatching password");
                            }
                        }

                        else

                        {

                            Response.Write("Password must have 8 digits");

                        }
                    }


                    else

                    {

                        Response.Write("Enter Email in correct format");

                    }

                }


                else

                {

                    Response.Write("Fill the Data's");

                }

            }

            catch (Exception ex)

            {

                Response.Write(ex.Message);

            }

            string mobile = Mobile.Text.Trim();

            if (System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^\d{10}$"))
            {
                // Valid - Proceed to insert/update
            }
            else
            {
                Response.Write("Mobile number must be exactly 10 digits.");
            }
        }
    }
}