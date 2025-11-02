using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HelabojunSystem;
using MySql.Data.MySqlClient;
using System.Data;

namespace helabojunapp.Repositories
{
    public class ReportRepository
    {
        // Get most selling items today
        public DataTable GetMostSellingToday()
        {
            using (var con = DB.GetConnection())
            {
                con.Open();

                string q = @"
                SELECT 
                    f.fname AS food_name,
                    SUM(oi.quantity) AS total_qty,
                    SUM(oi.line_total) AS total_income
                FROM order_items oi
                JOIN orders o ON oi.order_id = o.order_id
                JOIN food f ON oi.food_id = f.fid
                WHERE DATE(o.order_date) = CURDATE()
                GROUP BY f.fname
                ORDER BY total_qty DESC";

                MySqlCommand cmd = new MySqlCommand(q, con);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
