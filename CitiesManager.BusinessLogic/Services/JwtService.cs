using CitiesManager.BusinessLogic.DTO;
using CitiesManager.DataAccess.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CitiesManager.BusinessLogic.Services;

public class JwtService : IJwtService
{
	private readonly JwtSettings _jwtSettings;

	public JwtService(IOptions<JwtSettings> jwtOptions)
	{
		_jwtSettings = jwtOptions.Value;
	}

	public AuthenticationResponse CreateJwtToken(ApplicationUser user)
	{
		DateTime expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

		var claims = new List<Claim>
		{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
			new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
			new Claim(ClaimTypes.Name, user.PersonName ?? string.Empty)
		};

		var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
		var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

		var tokenGenerator = new JwtSecurityToken(
			issuer: _jwtSettings.Issuer,
			audience: _jwtSettings.Audience,
			claims: claims,
			expires: expiration,
			signingCredentials: signingCredentials
		);

		return new AuthenticationResponse()
		{
			Token = new JwtSecurityTokenHandler().WriteToken(tokenGenerator),
			Email = user.Email,
			PersonName = user.PersonName,
			Expiration = expiration,
			RefreshToken = GenerateRefreshToken(),
			RefreshTokenExpirationDateTime = DateTime.UtcNow.AddMinutes(_jwtSettings.RefreshTokenExpirationMinutes)
		};
	}

	private string GenerateRefreshToken()
	{
		byte[] bytes = new byte[64];
		using var randomNumberGenerator = RandomNumberGenerator.Create();
		randomNumberGenerator.GetBytes(bytes);
		return Convert.ToBase64String(bytes);
	}

	public ClaimsPrincipal? GetPrincipalFromJwtToken(string? token)
	{
		if (string.IsNullOrEmpty(token)) return null;

		var tokenValidationParameters = new TokenValidationParameters()
		{
			ValidateAudience = true,
			ValidAudience = _jwtSettings.Audience,
			ValidateIssuer = true,
			ValidIssuer = _jwtSettings.Issuer,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
			ValidateLifetime = false
		};

		var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();

		try
		{
			var principal = jwtSecurityTokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

			if (securityToken is not JwtSecurityToken jwtSecurityToken ||
				!jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
			{
				throw new SecurityTokenException("Invalid token algorithm");
			}

			return principal;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Token validation failed: {ex.Message}");
			return null;
		}
	}
}