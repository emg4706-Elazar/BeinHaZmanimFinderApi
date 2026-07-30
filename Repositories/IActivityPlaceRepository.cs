using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repositories;

public interface IActivityPlaceRepository
{
    Task<IEnumerable<ActivityPlace>> GetAllAsync();
    Task<ActivityPlace?> GetByIdAsync(int id);
    Task<ActivityPlace> CreateAsync(ActivityPlace place);
    Task<ActivityPlace?> UpdateAsync(int id, ActivityPlace place);
    Task<bool> DeleteAsync(int id);
}
