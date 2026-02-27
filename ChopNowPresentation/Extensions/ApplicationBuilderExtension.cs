using ChopNowDomain.Domain.Entity;
using ChopNowInfrastructure.DataSeed;
using Microsoft.AspNetCore.Identity;

namespace ChopNowPresentation.Extensions
{
    public static class ApplicationBuilderExtension
    {
        public static async Task SeedData(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var role = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var user = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            await SeedChopData.SeedRolesAsync(role);
            await SeedChopData.SeedUserAsync(user, role);
        }
    }
}
