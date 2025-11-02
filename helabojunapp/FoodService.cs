using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using helabojunapp.Repositories;
using HelabojunSystem.Models;


namespace helabojunapp.Services
{
    public class FoodService
    {
        private readonly FoodRepository repo = new FoodRepository();

        public List<Food> GetAllFoods() => repo.GetAllFoods();
        public List<Food> SearchFood(string k) => repo.SearchFood(k);
        public void AddFood(Food f) => repo.AddFood(f);
        public void UpdateFood(Food f) => repo.UpdateFood(f);
        public void DeleteFood(int id) => repo.DeleteFood(id);
    }
}

