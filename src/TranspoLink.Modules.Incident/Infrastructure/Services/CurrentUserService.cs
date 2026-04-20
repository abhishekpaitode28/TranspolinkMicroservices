using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Interfaces;

namespace TranspoLink.Modules.Incident.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
	private readonly IHttpContextAccessor _http;

	public CurrentUserService(IHttpContextAccessor http)
	{
		_http = http;
	}

	private ClaimsPrincipal User => _http.HttpContext?.User ?? new ClaimsPrincipal();

	public Guid UserId
	{
		get
		{
			var val = User.FindFirstValue(AppConstants.JwtClaimUserId);
			return Guid.TryParse(val, out var g) ? g : Guid.Empty;
		}
	}

	public string Role =>
		User.FindFirstValue(AppConstants.JwtClaimRole) ?? string.Empty;

	public string Email =>
		User.FindFirstValue(AppConstants.JwtClaimEmail) ?? string.Empty;

	public string Name =>
		User.FindFirstValue(AppConstants.JwtClaimName) ?? string.Empty;

	public bool IsAuthenticated =>
		User.Identity?.IsAuthenticated ?? false;

	public string IpAddress =>
		_http.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}