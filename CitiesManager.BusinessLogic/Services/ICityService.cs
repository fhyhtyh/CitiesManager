using CitiesManager.BusinessLogic.DTO;
using CitiesManager.DataAccess.Models;
using System.Linq.Expressions;

namespace CitiesManager.BusinessLogic.Services;

public interface ICityService
{
	Task<ICollection<City>> GetCitiesAsync();
	Task<ICollection<City>> GetFilteredCitiesAsync(Expression<Func<City, bool>> predicate);
	Task<City?> GetCityByIdAsync(Guid id);
	Task<City> AddCityAsync(CityCreate cityCreate);
	Task<City> UpdateCityAsync(City city);
	Task<bool> DeleteCityAsync(Guid id);
	Task<bool> CityExistsAsync(Guid id);
}