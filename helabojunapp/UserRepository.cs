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
    public class UserRepository
    {
        // Get all users
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string query = "SELECT id, username, role, Password FROM users";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = reader.GetInt32("id"),
                        Username = reader.GetString("username"),
                        Role = reader.GetString("role"),
                        Password = reader["Password"] != DBNull.Value ? reader.GetString("Password") : ""
                    });
                }
            }

            return users;
        }

        // Search users by id, username, role
        public List<User> SearchUsers(string keyword)
        {
            List<User> users = new List<User>();

            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string query = @"SELECT id, username, role, Password 
                                 FROM users 
                                 WHERE id LIKE @k OR username LIKE @k OR role LIKE @k";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        Id = reader.GetInt32("id"),
                        Username = reader.GetString("username"),
                        Role = reader.GetString("role"),
                        Password = reader["Password"] == DBNull.Value ? "" : reader.GetString("Password")
                    });
                }
            }

            return users;
        }

        // Update user
        public void UpdateUser(User user)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string query = "UPDATE users SET username=@u, role=@r, password=@p WHERE id=@i";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", user.Username);
                cmd.Parameters.AddWithValue("@r", user.Role);
                cmd.Parameters.AddWithValue("@p", user.Password);
                cmd.Parameters.AddWithValue("@i", user.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // Delete user
        public void DeleteUser(int id)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string query = "DELETE FROM users WHERE id=@i";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@i", id);
                cmd.ExecuteNonQuery();
            }
        }

        // Add user
        public void AddUser(User user)
        {
            using (MySqlConnection con = DB.GetConnection())
            {
                con.Open();
                string query = "INSERT INTO users(username, role, Password) VALUES(@u, @r, @p)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", user.Username);
                cmd.Parameters.AddWithValue("@r", user.Role);
                cmd.Parameters.AddWithValue("@p", user.Password);

                // default password or add parameter
                cmd.ExecuteNonQuery();
                
                
            }
        }
    }
}
