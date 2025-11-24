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
using helabojunapp.Services;
using HelabojunSystem.Models;



namespace helabojunapp
{



    public partial class ManagerDashboard : Form
    {

        FoodService foodService = new FoodService();
        Food selectedFood = null;


        public ManagerDashboard()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            lgdashboard bb = new lgdashboard();
            bb.Show();
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            if (fname.Text == "" || fprice.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!decimal.TryParse(fprice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Invalid price");
                return;
            }

            Food food = new Food
            {
                Name = fname.Text.Trim(),
                Price = price
            };

            foodService.AddFood(food);
            dgvFood.DataSource = foodService.GetAllFoods();

            ClearInputs();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ManagerDashboard_Load(object sender, EventArgs e)
        {
            dgvFood.DataSource = foodService.GetAllFoods();
        }

        private void fname_TextChanged(object sender, EventArgs e)
        {

        }

        private void fprice_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(fprice.Text.Trim(), out decimal price))
            {
                fprice.Text = price.ToString("0.00"); // force 2 decimal places
            }
            else
            {
                fprice.Text = "0.00";
            }
        }

        private void dgvFood_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedFood = (Food)dgvFood.Rows[e.RowIndex].DataBoundItem;


                fid.Text = selectedFood.Id.ToString();  // optional, read-only
                fname.Text = selectedFood.Name;
                fprice.Text = selectedFood.Price.ToString("0.00");
            }
        }

        private void ClearInputs()
        {
            fid.Clear();
            fname.Clear();
            fprice.Clear();
            selectedFood = null;
        }

        private void editbtn_Click(object sender, EventArgs e)
        {

            if (selectedFood == null)
            {
                MessageBox.Show("Select food item first");
                return;
            }

            selectedFood.Name = fname.Text.Trim();

            decimal price;
            if (decimal.TryParse(fprice.Text, out price))
            {
                selectedFood.Price = price;
            }
            else
            {
                MessageBox.Show("Invalid price. Please enter a valid number.");
                return;
            }

            foodService.UpdateFood(selectedFood);
            dgvFood.DataSource = null;
            dgvFood.DataSource = foodService.GetAllFoods();

            ClearInputs();

            MessageBox.Show("User updated successfully!");

        }

       

        private void deletebtn_Click(object sender, EventArgs e)
        {
            if (selectedFood == null)
            {
                MessageBox.Show("Please select a food item first!");
                return;
            }

            // Confirm before deleting
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{selectedFood.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                // Call service to delete from database
                foodService.DeleteFood(selectedFood.Id);

                // Refresh DataGridView
                dgvFood.DataSource = null;
                dgvFood.DataSource = foodService.GetAllFoods();

                // Clear inputs
                ClearInputs();

                // Reset selectedFood
                selectedFood = null;

                MessageBox.Show("Food deleted successfully ✅");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dgvFood.DataSource = foodService.SearchFood(txtSearch.Text.Trim());
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ChartsDashboard cc = new ChartsDashboard();
            cc.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            MostSellingDashboard mostSellingForm = new MostSellingDashboard();
            mostSellingForm.ShowDialog();
        }
    }
}
