namespace CitiesManager.DataAccess.Repositories;

using CitiesManager.DataAccess.Models;
using System.Linq.Expressions;

public interface ICityRepository
{
	Task<ICollection<City>> GetAllAsync();
	Task<ICollection<City>> GetFilteredAsync(Expression<Func<City, bool>> predicate);
	Task<City?> GetByIdAsync(Guid id);
	Task<City> AddAsync(City city);
	Task<City> UpdateAsync(City city);
	Task<bool> DeleteAsync(Guid id);
	Task<bool> ExistsAsync(Guid id);
}