using AutoMapper;
using CitiesManager.BusinessLogic.DTO;
using CitiesManager.DataAccess.Models;
using CitiesManager.DataAccess.Repositories;
using System.Linq.Expressions;

namespace CitiesManager.BusinessLogic.Services;

public class CityService : ICityService
{
	private readonly ICityRepository _cityRepository;
	private readonly IMapper _mapper;

	public CityService(ICityRepository cityRepository, IMapper mapper)
	{
		_cityRepository = cityRepository;
		_mapper = mapper;
	}

	public async Task<ICollection<City>> GetCitiesAsync()
	{
		return await _cityRepository.GetAllAsync();
	}

	public async Task<ICollection<City>> GetFilteredCitiesAsync(Expression<Func<City, bool>> predicate)
	{
		return await _cityRepository.GetFilteredAsync(predicate);
	}

	public async Task<City?> GetCityByIdAsync(Guid id)
	{
		return await _cityRepository.GetByIdAsync(id);
	}

	public async Task<City> AddCityAsync(CityCreate cityCreate)
	{
		if (cityCreate == null)
			throw new ArgumentNullException(nameof(cityCreate));

		var city = _mapper.Map<City>(cityCreate);

		return await _cityRepository.AddAsync(city);
	}

	public async Task<City> UpdateCityAsync(City city)
	{
		if (city == null)
			throw new ArgumentNullException(nameof(city));

		return await _cityRepository.UpdateAsync(city);
	}

	public async Task<bool> DeleteCityAsync(Guid id)
	{
		return await _cityRepository.DeleteAsync(id);
	}

	public async Task<bool> CityExistsAsync(Guid id)
	{
		return await _cityRepository.ExistsAsync(id);
	}
}