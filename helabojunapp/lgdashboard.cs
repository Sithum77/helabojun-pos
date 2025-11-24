using HelabojunSystem;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace helabojunapp
{
    public partial class lgdashboard : Form
    {
        public lgdashboard()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            string userRole = AuthService.LoginAndGetRole(username, password);

            if (userRole != null)
            {
                this.Hide();

                if (userRole == "Cashier")
                    new CashierDashboard().Show();
                else if (userRole == "Manager")
                    new ManagerDashboard().Show();
                else if (userRole == "Admin")
                    new AdminDashboard().Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {


           
           

           

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int borderThickness = -2;

            using (Pen pen = new Pen(Color.Green, borderThickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    panel1.Width - 1,
                    panel1.Height - 1
                );
            }
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            

        }
    }
}
