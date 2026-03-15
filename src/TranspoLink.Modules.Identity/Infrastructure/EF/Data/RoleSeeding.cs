using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Data
{
    public static class RoleSeeding
    {
        public static async Task SeedRoles(RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles = 
                {
                "Citizen", 
                "TrafficOfficer",
                "TransportOperator",
                "CityAdmin",
                "ComplianceOfficer",
            };

            foreach(var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    var r = new IdentityRole<Guid> { Name = role };
                    await roleManager.CreateAsync(r);
                }
            }

        }
    }
}
