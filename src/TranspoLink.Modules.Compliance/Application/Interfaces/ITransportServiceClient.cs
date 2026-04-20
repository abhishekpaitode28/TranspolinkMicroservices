using TranspoLink.Modules.Compliance.Application.DTOs;

namespace TranspoLink.Modules.Compliance.Application.Interfaces
{
	public interface ITransportServiceClient
	{
		Task<TransportInfoDto?> GetRouteByIdAsync(Guid routeId, string jwtToken);
	}
}