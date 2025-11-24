using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using helabojunapp.Repositories;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace helabojunapp
{
    public partial class MostSellingDashboard : Form
    {

        private ReportRepository reportRepo = new ReportRepository();
        public MostSellingDashboard()
        {
            InitializeComponent();
            LoadMostSellingChart();
            ShowIncomeInfo();
        }

        private void LoadMostSellingChart()
        {
            DataTable dt = reportRepo.GetMostSellingToday();

            chartMostSelling.Series.Clear();
            chartMostSelling.Titles.Clear();
            chartMostSelling.Titles.Add("MOST SELLING ITEMS TODAY");

            var series = chartMostSelling.Series.Add("Quantity Sold");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true; // show value on top of bars

            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(
                    row["food_name"].ToString(),
                    Convert.ToInt32(row["total_qty"])
                );
            }
            chartMostSelling.ChartAreas[0].AxisX.Title = "Food Name";
            chartMostSelling.ChartAreas[0].AxisY.Title = "Quantity Sold";
        }

        private void ShowIncomeInfo()
        {
            DataTable dt = reportRepo.GetMostSellingToday();
            decimal totalIncome = 0;

            foreach (DataRow row in dt.Rows)
                totalIncome += Convert.ToDecimal(row["total_income"]);

            lblMostSellingInfo.Text = "Today's Income: Rs. " + totalIncome.ToString("0.00");
        }


        private void MostSellingDashboard_Load(object sender, EventArgs e)
        {

        }

        private void chartMostSelling_Click(object sender, EventArgs e)
        {

        }

        private void lblMostSellingInfo_Click(object sender, EventArgs e)
        {

        }

        private void returnbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
          ManagerDashboard cc = new ManagerDashboard();
            cc.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // PDF save path
                string path = @"C:\Users\Sithum\Desktop\MostSellingReport.pdf";

                // Create PDF document
                Document doc = new Document();
                PdfWriter.GetInstance(doc, new System.IO.FileStream(path, System.IO.FileMode.Create));
                doc.Open();

                doc.Add(new Paragraph("***** Most Selling Food Report *****"));
                doc.Add(new Paragraph("Date: " + DateTime.Now.ToString("dd-MM-yyyy")));
                doc.Add(new Paragraph("===================================="));

                // Add table
                PdfPTable table = new PdfPTable(3); // 3 columns: Food Name, Qty Sold, Total Income
                table.AddCell("Food Name");
                table.AddCell("Quantity Sold");
                table.AddCell("Income (Rs.)");

                DataTable dt = reportRepo.GetMostSellingToday();
                decimal totalIncome = 0;

                foreach (DataRow row in dt.Rows)
                {
                    table.AddCell(row["food_name"].ToString());
                    table.AddCell(row["total_qty"].ToString());
                    table.AddCell(Convert.ToDecimal(row["total_income"]).ToString("0.00"));

                    totalIncome += Convert.ToDecimal(row["total_income"]);
                }

                doc.Add(table);
                doc.Add(new Paragraph("===================================="));
                doc.Add(new Paragraph("Total Income: Rs. " + totalIncome.ToString("0.00")));

                doc.Close();

                // Open PDF automatically
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });

                MessageBox.Show("PDF generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PDF: " + ex.Message);
            }
        }
    }
}
