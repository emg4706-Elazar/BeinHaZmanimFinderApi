using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Repositories;

namespace BeinHazmanimFinderAPI.Services;

public class AccommodationService : IAccommodationService
{
    private readonly IAccommodationRepository _repo;

    public AccommodationService(IAccommodationRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Accommodation>> SearcheAsync(string? city, decimal? maxPrice, bool? accessible)
    {
        var accommodations = await _repo.GetAllAsync();

        if (String.IsNullOrWhiteSpace(city))
        {
            accommodations = accommodations.
                Where(a => a.City == city);
        }

        if (maxPrice.HasValue)
        {
            accommodations = accommodations.
                Where(a => a.PricePerNight <= maxPrice);
        }

        if (accessible.HasValue)
        {
            accommodations = accommodations.
                Where(a => a.IsAccessible == accessible);
        }

        return accommodations;
    }



    public async Task<IEnumerable<Accommodation>> GetAllAsync() => await _repo.GetAllAsync();
    public async Task<Accommodation?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
    public async Task<Accommodation> CreateAsync(Accommodation accommodation) => await _repo.CreateAsync(accommodation);
    public async Task<Accommodation?> UpdateAsync(int id, Accommodation accommodation) => await _repo.UpdateAsync(id, accommodation);
    public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);
}
