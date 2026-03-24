using CitiesManager.BusinessLogic.DTO;
using CitiesManager.BusinessLogic.Services;
using CitiesManager.DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitiesManager.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CityController : ControllerBase
{
	private readonly ICityService _citiesService;

	public CityController(ICityService service)
	{
		_citiesService = service;
	}

	[HttpGet]
	public async Task<IActionResult> GetCities()
	{
		var result = await _citiesService.GetCitiesAsync();
		return Ok(result);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetCity(Guid id)
	{
		var city = await _citiesService.GetCityByIdAsync(id);

		if (city == null)
		{
			return NotFound();
		}

		return Ok(city);
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> PutCity(Guid id, City city)
	{
		if (id != city.Id)
		{
			return BadRequest("ID mismatch");
		}

		try
		{
			await _citiesService.UpdateCityAsync(city);
		}
		catch (KeyNotFoundException)
		{
			return NotFound();
		}
		catch (DbUpdateConcurrencyException)
		{
			if (!await _citiesService.CityExistsAsync(id))
			{
				return NotFound();
			}
			throw;
		}

		return NoContent();
	}

	[HttpPost]
	public async Task<ActionResult<City>> PostCity(CityCreate city)
	{
		var createdCity = await _citiesService.AddCityAsync(city);

		return CreatedAtAction(nameof(GetCity), new { id = createdCity.Id }, createdCity);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteCity(Guid id)
	{
		var deleted = await _citiesService.DeleteCityAsync(id);
		if (!deleted)
		{
			return NotFound();
		}

		return NoContent();
	}
}
