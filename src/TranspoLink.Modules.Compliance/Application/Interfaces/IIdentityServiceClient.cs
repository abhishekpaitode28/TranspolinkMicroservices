using TranspoLink.Modules.Compliance.Application.DTOs;

namespace TranspoLink.Modules.Compliance.Application.Interfaces
{
	public interface IIdentityServiceClient
	{
		Task<UserInfoDto?> GetUserByIdAsync(Guid userId, string jwtToken);
	}
}