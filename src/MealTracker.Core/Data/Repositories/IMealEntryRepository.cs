using MealTracker.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public interface IMealEntryRepository
{
    Task<List<MealEntry>> GetByDailyLogIdAsync(int dailyLogId);
    Task<MealEntry?> GetByIdAsync(int id);
    Task<int> CreateAsync(MealEntry entry);
    Task<bool> UpdateAsync(MealEntry entry);
    Task<bool> DeleteAsync(int id);
}
