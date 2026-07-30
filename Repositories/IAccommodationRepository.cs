using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repositories;

public interface IAccommodationRepository
{
    Task<IEnumerable<Accommodation>> GetAllAsync();
    Task<Accommodation?> GetByIdAsync(int id);
    Task<Accommodation> CreateAsync(Accommodation accommodation);
    Task<Accommodation?> UpdateAsync(int id, Accommodation accommodation);
    Task<bool> DeleteAsync(int id);

}
