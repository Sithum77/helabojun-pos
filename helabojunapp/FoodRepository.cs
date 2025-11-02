using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HelabojunSystem;
using HelabojunSystem.Models;
using MySql.Data.MySqlClient;


namespace helabojunapp.Repositories
{
    public class FoodRepository
    {
        // GET ALL
        public List<Food> GetAllFoods()
        {
            List<Food> foods = new List<Food>();

            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string q = "SELECT fid, fname, fprice FROM food";
                MySqlCommand cmd = new MySqlCommand(q, con);
                MySqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    foods.Add(new Food
                    {
                        Id = r.GetInt32("fid"),
                        Name = r.GetString("fname"),
                        Price = r.GetDecimal("fprice")
                    });
                }
            }
            return foods;
        }

        // ADD
        public void AddFood(Food food)
        {
           using (MySqlConnection con = DB.GetConnection())
    {
        con.Open();

        string query = @"INSERT INTO food (fname, fprice) 
                         VALUES (@name, @price)";

        MySqlCommand cmd = new MySqlCommand(query, con);
        cmd.Parameters.AddWithValue("@name", food.Name);
        cmd.Parameters.AddWithValue("@price", food.Price);

        cmd.ExecuteNonQuery();
    }
        }

        // UPDATE
        public void UpdateFood(Food food)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string q = "UPDATE food SET fname=@n, fprice=@p WHERE fid=@i";
                MySqlCommand cmd = new MySqlCommand(q, con);
                cmd.Parameters.AddWithValue("@i", food.Id);
                cmd.Parameters.AddWithValue("@n", food.Name);
                cmd.Parameters.AddWithValue("@p", food.Price);
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void DeleteFood(int id)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string q = "DELETE FROM food WHERE fid=@i";
                MySqlCommand cmd = new MySqlCommand(q, con);
                cmd.Parameters.AddWithValue("@i", id);
                cmd.ExecuteNonQuery();
            }
        }

        // SEARCH (ID exact, Name partial)
        public List<Food> SearchFood(string keyword)
        {
            List<Food> foods = new List<Food>();

            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();

                int id;
                bool isId = int.TryParse(keyword, out id);

                string q = isId
                    ? "SELECT fid,fname,fprice FROM food WHERE fid=@id"
                    : "SELECT fid,fname,fprice FROM food WHERE fname LIKE @k";

                MySqlCommand cmd = new MySqlCommand(q, con);

                if (isId)
                    cmd.Parameters.AddWithValue("@id", id);
                else
                    cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

                MySqlDataReader r = cmd.ExecuteReader();

                while (r.Read())
                {
                    foods.Add(new Food
                    {
                        Id = r.GetInt32("fid"),
                        Name = r.GetString("fname"),
                        Price = r.GetDecimal("fprice")
                    });
                }
            }
            return foods;
        }
    }
}
