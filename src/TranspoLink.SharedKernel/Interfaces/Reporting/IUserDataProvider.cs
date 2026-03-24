using System;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting
{
    public interface IUserDataProvider
    {
        // Particular user-oda name eduka
        Task<string> GetUserNameAsync(Guid userId);

        // Dashboard-la kaata active users count
        Task<int> GetActiveUserCountAsync();

        // Roles wise user distribution (Admin/Officer/Citizen)
        Task<UserRoleSummary> GetUserRoleSummaryAsync();
    }

    public class UserRoleSummary
    {
        public int TotalAdmins { get; set; }
        public int TotalOfficers { get; set; }
        public int TotalCitizens { get; set; }
        public int TotalOperators { get; set; }
    }
}