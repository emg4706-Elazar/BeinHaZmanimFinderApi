using BeinHazmanimFinderAPI.Repositories;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Services;

public class ActivityPlaceService: IActivityPlaceService
{
    private readonly IActivityPlaceRepository _repo;

    public ActivityPlaceService(IActivityPlaceRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<ActivityPlace>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<ActivityPlace?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
    public async Task<ActivityPlace> CreateAsync(ActivityPlace place) => await _repo.CreateAsync(place);
    public async Task<ActivityPlace?> UpdateAsync(int id, ActivityPlace place) => await _repo.UpdateAsync(id, place);
    public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);
}
