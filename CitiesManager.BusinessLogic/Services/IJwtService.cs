using CitiesManager.BusinessLogic.DTO;
using CitiesManager.DataAccess.Identity;
using System.Security.Claims;

namespace CitiesManager.BusinessLogic.Services;

public interface IJwtService
{
	AuthenticationResponse CreateJwtToken(ApplicationUser user);
	ClaimsPrincipal? GetPrincipalFromJwtToken(string? token);
}
