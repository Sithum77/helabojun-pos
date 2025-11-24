using HelabojunSystem;
using iTextSharp.text.pdf;
using iTextSharp.text;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;



namespace helabojunapp
{
    public partial class ChartsDashboard : Form
    {
        public ChartsDashboard()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }



        private void ChartsDashboard_Load(object sender, EventArgs e)
        {
            chart1.Series.Clear();

            ChartArea area = chart1.ChartAreas[0];

            // X Axis (Hour)
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Format = "DAY";
            area.AxisX.Title = "DAY";

            // Y Axis (Income)
            area.AxisY.Title = "Income";

            Series series = new Series("DAY INCOME");
            series.ChartType = SeriesChartType.Column;
            series.XValueType = ChartValueType.DateTime;

            chart1.Series.Add(series);

            LoadDailyChart(series);
        }

        private void chart1_Click_1(object sender, EventArgs e)
        {


        }

        private void LoadDailyChart(Series series)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                string query = @"
            SELECT 
                DATE(order_date) AS order_day,
                SUM(total_price) AS income
            FROM orders
            WHERE order_date >= DATE_SUB(CURDATE(), INTERVAL 7 DAY)
            GROUP BY DATE(order_date)
            ORDER BY order_day";

                MySqlCommand cmd = new MySqlCommand(query, con);
                con.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime day = reader.GetDateTime("order_day");
                        decimal income = reader.GetDecimal("income");

                        series.Points.AddXY(day.ToString("dd-MM"), income);
                    }
                }
            }
        }
            

            private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerDashboard cc = new ManagerDashboard();
            cc.Show();
        }

        private void PDFGENARATE_Click(object sender, EventArgs e)
        {

        }
        private void PDFGenerate_Click(object sender, EventArgs e)
        {
        }

        private void PDFGenerate_Click_1(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\Users\Sithum\Desktop\IncomeReport.pdf";

                Document doc = new Document();
                PdfWriter.GetInstance(doc, new System.IO.FileStream(path, System.IO.FileMode.Create));
                doc.Open();

                doc.Add(new Paragraph("***** Income Report *****"));
                doc.Add(new Paragraph("Date: " + DateTime.Now.ToString("dd-MM-yyyy")));
                doc.Add(new Paragraph("===================================="));

                PdfPTable table = new PdfPTable(2);
                table.AddCell("Hour/Day");
                table.AddCell("Income (Rs.)");

                decimal totalIncome = 0; // Track total

                using (MySqlConnection con = DB.GetConnection())
                {
                    string query = @"
                SELECT 
                    HOUR(order_date) AS order_hour,
                    SUM(total_price) AS income
                FROM orders
                WHERE DATE(order_date) = CURDATE()
                GROUP BY HOUR(order_date)
                ORDER BY order_hour";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    con.Open();

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int hour = reader.GetInt32("order_hour");
                            decimal income = reader.GetDecimal("income");

                            table.AddCell(hour + ":00");
                            table.AddCell(income.ToString("0.00"));

                            totalIncome += income; // Add to total
                        }
                    }
                }

                doc.Add(table);

                doc.Add(new Paragraph("===================================="));
                doc.Add(new Paragraph("Total Income: Rs. " + totalIncome.ToString("0.00"))); // Total at bottom
                doc.Add(new Paragraph("===================================="));

                doc.Close();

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

