using MealTracker.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public interface IMacroGoalRepository
{
    Task<List<MacroGoal>> GetAllAsync();
    Task<MacroGoal?> GetActiveAsync();
    Task<MacroGoal?> GetByIdAsync(int id);
    Task<int> CreateAsync(MacroGoal goal);
    Task<bool> UpdateAsync(MacroGoal goal);
    Task<bool> DeleteAsync(int id);
    Task<bool> SetActiveAsync(int id);
}
