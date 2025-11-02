using HelabojunSystem;
using MySql.Data.MySqlClient;
using System;

using helabojunapp.Repositories;
using HelabojunSystem.Models;
using System.Collections.Generic;

namespace helabojunapp.Services
{
    public class AdminService
    {
        UserRepository repo = new UserRepository();

        // Get all users
        public List<User> GetUsers()
        {
            return repo.GetAllUsers();
        }

        // Search users
        public List<User> SearchUsers(string keyword)
        {
            return repo.SearchUsers(keyword);
        }

        // Add user
        public void AddUser(User user)
        {
            repo.AddUser(user);
        }

        // Update user
        public void UpdateUser(User user)
        {
            repo.UpdateUser(user);
        }

        // Delete user
        public void DeleteUser(int id)
        {
            repo.DeleteUser(id);
        }
    }
}

