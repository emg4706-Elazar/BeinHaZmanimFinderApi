using BeinHazmanimFinderAPI.Enums;
using BeinHazmanimFinderAPI.Models;

namespace BeinHazmanimFinderAPI.Repositories
{
    public class ActivityPlaceRepository: IActivityPlaceRepository
    {
        private readonly List<ActivityPlace> _places = new();
        private int _nextId = 1;

        public async Task<IEnumerable<ActivityPlace>> GetAllAsync()
        {
            await Task.Delay(10);

            return _places;
        }

        public async Task<ActivityPlace?> GetByIdAsync(int id)
        {
            await Task.Delay(10);

            var place = _places.FirstOrDefault(a => a.Id == id);

            if (place == null)
            {
                return null;
            }

            return place;
        }

        public async Task<ActivityPlace> CreateAsync(ActivityPlace place)
        {
            place.Id = _nextId++;

            await Task.Delay(10);

            _places.Add(place);

            return place;
        }

        public async Task<ActivityPlace?> UpdateAsync(int id, ActivityPlace place)
        {
            await Task.Delay(10);

            var existing = _places.FirstOrDefault(a => a.Id == id);

            if (existing == null)
            {
                return null;
            }

            existing.Category = place.Category;
            existing.City = place.City;
            existing.Area = place.Area;
            existing.TargetAudience = place.TargetAudience;
            existing.PricePerPerson = place.PricePerPerson;
            existing.MinimumAge = place.MinimumAge;
            existing.AvailableDate = place.AvailableDate;
            existing.IsAccessible = place.IsAccessible;
            existing.RequiresKashrut = place.RequiresKashrut;
            existing.KashrutAuthority = place.KashrutAuthority;

            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await Task.Delay(10);

            var place = _places.FirstOrDefault(a => a.Id == id);

            if (place == null)
            {
                return false;
            }

            _places.Remove(place);

            return true;
        }
    }
}
