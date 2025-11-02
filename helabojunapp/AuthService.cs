using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HelabojunSystem;


using MySql.Data.MySqlClient;

namespace helabojunapp
{
    public class AuthService
    {
        public static string LoginAndGetRole(string username, string password)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                try
                {
                    con.Open();
                    string query = "SELECT role FROM users WHERE username=@u AND password=@p";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        return result.ToString();
                    else
                        return null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return null;
                }
            }
        }

    }
}

