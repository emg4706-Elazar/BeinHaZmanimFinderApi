using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Services;

public interface IAccommodationService
{
    Task<IEnumerable<Accommodation>> GetAllAsync();
    Task<Accommodation?> GetByIdAsync(int id);
    Task<Accommodation> CreateAsync(Accommodation accommodation);
    Task<Accommodation?> UpdateAsync(int id, Accommodation accommodation);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Accommodation>> SearcheAsync(string? city, decimal? maxPrice, bool? accessible);
}
