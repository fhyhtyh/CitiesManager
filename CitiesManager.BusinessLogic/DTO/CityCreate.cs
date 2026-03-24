using System.ComponentModel.DataAnnotations;

namespace CitiesManager.BusinessLogic.DTO;

public class CityCreate
{
	[Required(ErrorMessage = "City Name can't be blank")]
	public string? Name { get; set; }
}
