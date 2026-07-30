using BeinHazmanimFinderAPI.Models;


namespace BeinHazmanimFinderAPI.Repositories;

public class AccomodationRepository: IAccommodationRepository
{
    private readonly List<Accommodation> _accommodations = new();
    private int _nextId = 1;

    public async Task<IEnumerable<Accommodation>> GetAllAsync()
    {
        await Task.Delay(10);

        return _accommodations;
    }

    public async Task<Accommodation?> GetByIdAsync(int id)
    {
        await Task.Delay(10);

        var accommodation = _accommodations.FirstOrDefault(a => a.Id == id);

        if (accommodation == null)
        {
            return null;
        }

        return accommodation;
    }

    public async Task<Accommodation> CreateAsync(Accommodation accommodation)
    {
        accommodation.Id = _nextId++;

        await Task.Delay(10);

        _accommodations.Add(accommodation);

        return accommodation;
    }

    public async Task<Accommodation?> UpdateAsync(int id, Accommodation accommodation)
    {
        await Task.Delay(10);

        var existing = _accommodations.FirstOrDefault(a => a.Id == id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = accommodation.Name;
        existing.AccommodationType = accommodation.AccommodationType;
        existing.City = accommodation.City;
        existing.Area = accommodation.Area;
        existing.KashrutAuthority = accommodation.KashrutAuthority;
        existing.PricePerNight = accommodation.PricePerNight;
        existing.AvailableFrom = accommodation.AvailableFrom;
        existing.IsAccessible = accommodation.IsAccessible;
        existing.IsAbroad = accommodation.IsAbroad;

        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await Task.Delay(10);

        var accommodation = _accommodations.FirstOrDefault(a => a.Id == id);

        if (accommodation == null)
        {
            return false;
        }

        _accommodations.Remove(accommodation);

        return true;
    }
}
