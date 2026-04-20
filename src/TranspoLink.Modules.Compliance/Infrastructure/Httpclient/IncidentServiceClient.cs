using System.Net.Http.Headers;
using System.Text.Json;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Compliance.Infrastructure.HttpClients
{
	public class IncidentServiceClient : IIncidentServiceClient
	{
		private readonly HttpClient _httpClient;
		private readonly ILogger<IncidentServiceClient> _logger;

		public IncidentServiceClient(
			HttpClient httpClient,
			ILogger<IncidentServiceClient> logger)
		{
			_httpClient = httpClient;
			_logger = logger;
		}

		public async Task<IncidentInfoDto?> GetIncidentByIdAsync(
			Guid incidentId, string jwtToken)
		{
			try
			{
				_httpClient.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", jwtToken);

				// Calls: GET http://localhost:5002/api/incidents/{id}
				var response = await _httpClient.GetAsync(
					$"api/incidents/{incidentId}");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"Incident service returned {Status} for IncidentId {Id}",
						response.StatusCode, incidentId);
					return null;
				}

				var json = await response.Content.ReadAsStringAsync();
				var options = new JsonSerializerOptions
				{ PropertyNameCaseInsensitive = true };

				try
				{
					var apiResponse = JsonSerializer
						.Deserialize<ApiResponse<IncidentInfoDto>>(json, options);
					return apiResponse?.Data;
				}
				catch (JsonException ex)
				{
					_logger.LogWarning(ex,
						"Could not deserialize Incident response for Id {Id}", incidentId);
					return null;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Failed to reach Incident service for Id {Id}", incidentId);
				return null;
			}
		}
	}
}