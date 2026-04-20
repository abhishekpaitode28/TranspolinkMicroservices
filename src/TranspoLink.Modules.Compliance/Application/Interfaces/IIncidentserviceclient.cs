using TranspoLink.Modules.Compliance.Application.DTOs;

namespace TranspoLink.Modules.Compliance.Application.Interfaces
{
	public interface IIncidentServiceClient
	{
		Task<IncidentInfoDto?> GetIncidentByIdAsync(Guid incidentId, string jwtToken);
	}
}