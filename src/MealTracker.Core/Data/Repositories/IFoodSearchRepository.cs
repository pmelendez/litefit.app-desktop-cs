using MealTracker.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public interface IFoodSearchRepository
{
    Task<List<USDAFood>> SearchAsync(string query, int limit = 50);
    Task<USDAFood?> GetByIdAsync(int fdcId);
}
