namespace CitiesManager.BusinessLogic.DTO;

public class JwtSettings
{
	public string Key { get; set; } = string.Empty;
	public string Issuer { get; set; } = string.Empty;
	public string Audience { get; set; } = string.Empty;
	public int ExpirationMinutes { get; set; }
	public int RefreshTokenExpirationMinutes { get; set; }
}