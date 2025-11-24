using HelabojunSystem;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using helabojunapp.Repositories;
using HelabojunSystem.Models;



namespace helabojunapp


{
    public partial class CashierDashboard : Form
    {
        private FoodRepository foodRepo = new FoodRepository();
        private OrderRepository orderRepo = new OrderRepository();
        private List<OrderItem> tempCart = new List<OrderItem>();
        private decimal totalPrice = 0;

        public CashierDashboard()
        {
            InitializeComponent();
            LoadFoodDropdown();
        }

        // Load food names to ComboBox
        private void LoadFoodDropdown()
        {
            var foods = foodRepo.GetAllFoods();
            cmbFoodName.DataSource = foods;
            cmbFoodName.DisplayMember = "Name";
            cmbFoodName.ValueMember = "Id";
        }



        private void RefreshCartGrid()
        {
            dgvTempOrder.DataSource = null;
            dgvTempOrder.DataSource = tempCart;
            totalPrice = 0;
            foreach (var item in tempCart)
                totalPrice += item.LineTotal;

            txtTotalAmount.Text = totalPrice.ToString("0.00");
        }

        private void ClearInputs()
        {
            nudQuantity.Text = "1";
            txtLineTotal.Text = "0.00";
        }




        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFoodSearch_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void numQty_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            lgdashboard bb = new lgdashboard();
            bb.Show();
        }

        private void CashierDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                // PDF save path
                string path = @"C:\Users\Sithum\Desktop\receipt.pdf";

                // Create PDF document
                Document doc = new Document();
                PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));
                doc.Open();

                // Add receipt content
                doc.Add(new Paragraph("***** RECEIPT *****"));
                doc.Add(new Paragraph("Date: " + DateTime.Now));
                doc.Add(new Paragraph("Customer: John Doe"));
                doc.Add(new Paragraph("Amount: $100"));
                doc.Add(new Paragraph("Thank you for your purchase!"));

                doc.Close();

                // Open PDF automatically
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

                MessageBox.Show("PDF created and opened successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbFoodName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFoodName.SelectedItem == null) return;

            Food food = (Food)cmbFoodName.SelectedItem;
            txtPrice.Text = food.Price.ToString("0.00");
            nudQuantity.Value = 1;
            txtLineTotal.Text = food.Price.ToString("0.00");
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvTempOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            if (cmbFoodName.SelectedItem == null)
            {
                txtLineTotal.Text = "0.00";
                return;
            }

            Food food = (Food)cmbFoodName.SelectedItem;
            int qty = (int)nudQuantity.Value;

            if (qty <= 0)
            {
                txtLineTotal.Text = "0.00";
                return;
            }

            decimal lineTotal = food.Price * qty;
            txtLineTotal.Text = lineTotal.ToString("0.00");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbFoodName.SelectedItem is Food selectedFood &&
                int.TryParse(nudQuantity.Text, out int qty))
            {
                var item = new OrderItem
                {
                    FoodId = selectedFood.Id,
                    FoodName = selectedFood.Name,
                    Price = selectedFood.Price,
                    Quantity = qty,
                    LineTotal = selectedFood.Price * qty
                };
                tempCart.Add(item);
                RefreshCartGrid();
                ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tempCart.Clear();
            RefreshCartGrid();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvTempOrder.CurrentRow != null)
            {
                tempCart.RemoveAt(dgvTempOrder.CurrentRow.Index);
                RefreshCartGrid();
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (tempCart.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            // Create order
            var order = new Order
            {
                Date = DateTime.Now,
                Total = totalPrice
            };

            // Save to orders table and get order_id
            int orderId = orderRepo.AddOrder(order);

            // Save items to order_items table
            orderRepo.AddOrderItems(tempCart, orderId);

            // Generate PDF
            GeneratePDFReceipt(orderId, tempCart);

            // Clear temp cart
            tempCart.Clear();
            RefreshCartGrid();

            MessageBox.Show("Order placed successfully!");
        }

        private void GeneratePDFReceipt(int orderId, List<OrderItem> items)
        {
            string path = @"C:\Users\Sithum\Desktop\receipt.pdf";

            Document doc = new Document();
            PdfWriter.GetInstance(doc, new System.IO.FileStream(path, System.IO.FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("Helabojun Receipt"));
            doc.Add(new Paragraph("Order ID: " + orderId));
            doc.Add(new Paragraph("Date: " + DateTime.Now.ToString()));
            doc.Add(new Paragraph("===================================="));

            PdfPTable table = new PdfPTable(4);
            table.AddCell("Food");
            table.AddCell("Price");
            table.AddCell("Qty");
            table.AddCell("Line Total");

            foreach (var item in items)
            {
                table.AddCell(item.FoodName);
                table.AddCell(item.Price.ToString("0.00"));
                table.AddCell(item.Quantity.ToString());
                table.AddCell(item.LineTotal.ToString("0.00"));
            }

            doc.Add(table);
            doc.Add(new Paragraph("===================================="));
            doc.Add(new Paragraph("Total: " + totalPrice.ToString("0.00")));

            doc.Close();

        }

        private void myPDFButton_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("PDF generation works!");
        }

        private void txtLineTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFoodId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
