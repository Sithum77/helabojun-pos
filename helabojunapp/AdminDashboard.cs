using HelabojunSystem;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using helabojunapp.Services;
using HelabojunSystem.Models;

namespace helabojunapp
{
    public partial class AdminDashboard : Form
    {
        AdminService adminService = new AdminService();
        User selectedUser = null;

        public AdminDashboard()
        {
            InitializeComponent();
            LoadUsers();
        }
        private void ClearInputs()
        {
            txtPassword.Text = ""; // clear password
            txtUsername.Text = "";                       // optional: clear other fields
            txtId.Text = "";                       // txtUsername.Text = "";
            cmbRole.SelectedIndex = -1;                                       // txtId.Text = "";
                                                                              // cmbRole.SelectedIndex = -1;
        }
        void LoadUsers()
        {
            List<User> users = adminService.GetUsers();
            dgvUsers.DataSource = users;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void USERNAME_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lgbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            lgdashboard bb = new lgdashboard();
            bb.Show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            User newUser = new User
            {
                Username = txtUsername.Text.Trim(),
                Role = cmbRole.Text.Trim(),
                Password = txtPassword.Text.Trim() 
            };

            adminService.AddUser(newUser);
            LoadUsers();
            MessageBox.Show("User added successfully!");

            ClearInputs();

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

            



            int radius = 30; 

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            // Top Left
            path.AddArc(0, 0, radius, radius, 180, 90);

            // Top Right
            path.AddArc(panel5.Width - radius, 0, radius, radius, 270, 90);

            // Bottom Right
            path.AddArc(panel5.Width - radius, panel5.Height - radius, radius, radius, 0, 90);

            // Bottom Left
            path.AddArc(0, panel5.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

           
            panel5.Region = new Region(path);

    
            using (Pen pen = new Pen(Color.Gray, 1))
            {
                e.Graphics.DrawPath(pen, path);
            }


            

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

            int radius = 30; 

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            // Top Left
            path.AddArc(0, 0, radius, radius, 180, 90);

            // Top Right
            path.AddArc(panel8.Width - radius, 0, radius, radius, 270, 90);

            // Bottom Right
            path.AddArc(panel5.Width - radius, panel5.Height - radius, radius, radius, 0, 90);

            // Bottom Left
            path.AddArc(0, panel5.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            
            panel8.Region = new Region(path);

        
            using (Pen pen = new Pen(Color.Gray, 1))
            {
                e.Graphics.DrawPath(pen, path);
            }

        }

        

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
             
            dgvUsers.DataSource = adminService.SearchUsers(keyword);
            ClearInputs();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)


            {
                
                selectedUser = (User)dgvUsers.Rows[e.RowIndex].DataBoundItem;
                txtUsername.Text = selectedUser.Username;
                cmbRole.Text = selectedUser.Role;
                txtPassword.Text = selectedUser.Password;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;

            selectedUser.Username = txtUsername.Text.Trim();
            selectedUser.Role = cmbRole.Text.Trim();
            selectedUser.Password = txtPassword.Text.Trim();

            adminService.UpdateUser(selectedUser);
            LoadUsers();
            MessageBox.Show("User updated successfully!");

            ClearInputs();
        }
        

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUser == null) return;

            var result = MessageBox.Show("Are you sure?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                adminService.DeleteUser(selectedUser.Id);
                LoadUsers();
                MessageBox.Show("User deleted successfully!");

               
            }
            ClearInputs();
        }
    }
}
