namespace CitiesManager.DataAccess.Repositories;

using CitiesManager.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

public class CityRepository : ICityRepository
{
	private readonly CitiesDbContext _dbContext;

	public CityRepository(CitiesDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<ICollection<City>> GetAllAsync()
	{
		return await _dbContext.Cities.ToListAsync();
	}

	public async Task<ICollection<City>> GetFilteredAsync(Expression<Func<City, bool>> predicate)
	{
		return await _dbContext.Cities.Where(predicate).ToListAsync();
	}

	public async Task<City?> GetByIdAsync(Guid id)
	{
		return await _dbContext.Cities.FirstOrDefaultAsync(c => c.Id == id);
	}

	public async Task<City> AddAsync(City city)
	{
		await _dbContext.Cities.AddAsync(city);
		await _dbContext.SaveChangesAsync();
		return city;
	}

	public async Task<City> UpdateAsync(City city)
	{
		var existingCity = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Id == city.Id);

		if (existingCity == null)
			throw new KeyNotFoundException($"City with ID {city.Id} not found.");

		existingCity.Name = city.Name;

		await _dbContext.SaveChangesAsync();
		return existingCity;
	}

	public async Task<bool> DeleteAsync(Guid id)
	{
		var city = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Id == id);
		if (city == null) return false;

		_dbContext.Cities.Remove(city);
		await _dbContext.SaveChangesAsync();
		return true;
	}

	public async Task<bool> ExistsAsync(Guid id)
	{
		return await _dbContext.Cities.AnyAsync(x => x.Id == id);
	}
}