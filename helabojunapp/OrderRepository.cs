using HelabojunSystem;
using HelabojunSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace helabojunapp.Repositories
{
    public class OrderRepository
    {
        // Add order and return last inserted order_id
        public int AddOrder(Order order)
        {
            using (var con = DB.GetConnection())
            {
                con.Open();
                string q = "INSERT INTO orders(order_date, total_price) VALUES(@d, @t); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(q, con);
                cmd.Parameters.AddWithValue("@d", order.Date);
                cmd.Parameters.AddWithValue("@t", order.Total);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Add order items for that order_id
        public void AddOrderItems(List<OrderItem> items, int orderId)
        {
            using (var con = DB.GetConnection())
            {
                con.Open();
                foreach (var item in items)
                {
                    string q = @"INSERT INTO order_items(order_id, food_id, quantity, line_total)
                                 VALUES(@oid, @fid, @qty, @line)";
                    MySqlCommand cmd = new MySqlCommand(q, con);
                    cmd.Parameters.AddWithValue("@oid", orderId);
                    cmd.Parameters.AddWithValue("@fid", item.FoodId);
                    cmd.Parameters.AddWithValue("@qty", item.Quantity);
                    cmd.Parameters.AddWithValue("@line", item.LineTotal);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Optional: Get sales report
        public List<Order> GetOrders()
        {
            List<Order> orders = new List<Order>();
            using (var con = DB.GetConnection())
            {
                con.Open();
                string q = "SELECT order_id, order_date, total_price FROM orders";
                MySqlCommand cmd = new MySqlCommand(q, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    orders.Add(new Order
                    {
                        Id = reader.GetInt32("order_id"),
                        Date = reader.GetDateTime("order_date"),
                        Total = reader.GetDecimal("total_price")
                    });
                }
            }
            return orders;
        }
    }
}
