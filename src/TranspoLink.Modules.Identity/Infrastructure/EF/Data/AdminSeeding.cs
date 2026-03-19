using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Data
{
    public class AdminSeeding
    {

        public static async Task SeedAdminUser(
            UserManager<ApplicationUser> userManager
            )
        {
            const string adminEmail = "admin@gmail.com";
            const string adminPassword = "Admin@123";


            var adminExists=await userManager.FindByEmailAsync(adminEmail);

            if (adminExists != null)
            {
                return;
            }
            var admin=new ApplicationUser
            {
               Id=Guid.NewGuid(),
               FullName="Admin",
               Email=adminEmail,
               UserName=adminEmail,
               PhoneNumber="7439644902",
               Role=UserRole.Admin,
               isActive=true,
               CreatedAt=DateTime.UtcNow
            };

            var result=await userManager.CreateAsync(admin,adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, UserRole.Admin.ToString());
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to seed admin user: {errors}");
            }
        }

    }
}

