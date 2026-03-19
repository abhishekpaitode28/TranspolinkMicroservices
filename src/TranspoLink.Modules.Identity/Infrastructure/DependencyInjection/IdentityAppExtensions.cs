using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.Modules.Identity.Infrastructure.EF.Data;

namespace TranspoLink.Modules.Identity.Infrastructure.DependencyInjection
{
    public static class IdentityAppExtensions
    {
        public static async Task SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            await RoleSeeding.SeedRoles(roleManager);

            var userManager=scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            await AdminSeeding.SeedAdminUser(userManager);
        }
    }
}
