using System.Net.Http.Headers;
using System.Text.Json;
using TranspoLink.Modules.Compliance.Application.DTOs;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.SharedKernel.Response;

namespace TranspoLink.Modules.Compliance.Infrastructure.HttpClients
{
	public class TransportServiceClient : ITransportServiceClient
	{
		private readonly HttpClient _httpClient;
		private readonly ILogger<TransportServiceClient> _logger;

		public TransportServiceClient(
			HttpClient httpClient,
			ILogger<TransportServiceClient> logger)
		{
			_httpClient = httpClient;
			_logger = logger;
		}

		public async Task<TransportInfoDto?> GetRouteByIdAsync(
			Guid routeId, string jwtToken)
		{
			try
			{
				_httpClient.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", jwtToken);

				// Calls: GET http://localhost:5004/api/transportroute/get-routeById/{id}
				var response = await _httpClient.GetAsync(
					$"api/transportroute/get-routeById/{routeId}");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"Transport service returned {Status} for RouteId {Id}",
						response.StatusCode, routeId);
					return null;
				}

				var json = await response.Content.ReadAsStringAsync();
				var options = new JsonSerializerOptions
				{ PropertyNameCaseInsensitive = true };

				try
				{
					var apiResponse = JsonSerializer
						.Deserialize<ApiResponse<TransportInfoDto>>(json, options);
					return apiResponse?.Data;
				}
				catch (JsonException ex)
				{
					_logger.LogWarning(ex,
						"Could not deserialize Transport response for Id {Id}", routeId);
					return null;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Failed to reach Transport service for RouteId {Id}", routeId);
				return null;
			}
		}
	}
}