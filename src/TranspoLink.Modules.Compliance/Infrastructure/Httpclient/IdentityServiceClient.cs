using System.Net.Http.Headers;
using System.Text.Json;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Compliance.Infrastructure.HttpClients
{
	public class IdentityServiceClient : IIdentityServiceClient
	{
		private readonly HttpClient _httpClient;
		private readonly ILogger<IdentityServiceClient> _logger;

		public IdentityServiceClient(
			HttpClient httpClient,
			ILogger<IdentityServiceClient> logger)
		{
			_httpClient = httpClient;
			_logger = logger;
		}

		// ── Single user fetch — used by GetAuditsAsync (single audit) ─────────
		public async Task<UserInfoDto?> GetUserByIdAsync(Guid userId, string jwtToken)
		{
			try
			{
				_httpClient.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", jwtToken);

				var response = await _httpClient.GetAsync(
					$"api/users/Get-UserById/{userId}");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"Identity service returned {Status} for OfficerId {UserId}",
						response.StatusCode, userId);
					return null;
				}

				var json = await response.Content.ReadAsStringAsync();
				var options = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				};

				var apiResponse = JsonSerializer
					.Deserialize<ApiResponse<UserInfoDto>>(json, options);

				return apiResponse?.Data;
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Could not reach Identity service for OfficerId {UserId}", userId);
				return null;
			}
		}

		// ── Batch user fetch — used by GetAllAuditsAsync to fix N+1 ───────────
		// Sends ONE HTTP call with all officer IDs instead of N separate calls.
		// Returns a Dictionary<Guid, UserInfoDto> for O(1) lookup per audit.
		public async Task<Dictionary<Guid, UserInfoDto>> GetUsersByIdsAsync(
			List<Guid> userIds, string jwtToken)
		{
			// Return empty dict if no ids provided
			if (userIds == null || userIds.Count == 0)
				return new Dictionary<Guid, UserInfoDto>();

			try
			{
				_httpClient.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", jwtToken);

				// POST list of GUIDs → Identity returns list of UserInfoDto
				// Calls: POST http://localhost:5001/api/users/get-users-by-ids
				var response = await _httpClient.PostAsJsonAsync(
					"api/users/get-users-by-ids", userIds);

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"Identity service returned {Status} for batch user fetch",
						response.StatusCode);
					return new Dictionary<Guid, UserInfoDto>();
				}

				var json = await response.Content.ReadAsStringAsync();
				var options = new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				};

				var apiResponse = JsonSerializer
					.Deserialize<ApiResponse<List<UserInfoDto>>>(json, options);

				// Convert list → dictionary keyed by user Id for fast lookup
				return apiResponse?.Data?
					.ToDictionary(u => u.Id, u => u)
					?? new Dictionary<Guid, UserInfoDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex, "Batch user fetch from Identity failed");
				return new Dictionary<Guid, UserInfoDto>();
			}
		}
	}
}