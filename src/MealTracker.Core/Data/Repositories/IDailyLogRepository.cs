using MealTracker.Core.Models;
using System;
using System.Threading.Tasks;

namespace MealTracker.Core.Data.Repositories;

public interface IDailyLogRepository
{
    Task<DailyLog?> GetByDateAsync(DateOnly date);
    Task<DailyLog> GetOrCreateAsync(DateOnly date);
    Task<int> CreateAsync(DailyLog log);
    Task<bool> UpdateAsync(DailyLog log);
}
