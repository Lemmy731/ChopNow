using ChopNowDomain.Domain.Entity;
using ChopNowDomain.Domain.Enum;
using ChopNowInfrastructure.DataContext;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.DataSeed
{
    public static class SeedChopData
    {
    
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            var roles = new[]
            {
            new Role
            {
                Name = UserRolesEnum.Customer.ToString(),
                NormalizedName = UserRolesEnum.Customer.ToString().ToUpper(),
                AllowedForFoundation = false
            }
        };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name))
                {
                    await roleManager.CreateAsync(role);
                }
            }
        }
        public static async Task SeedUserAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            //please use this email and password to log in
            const string Email = "johndoe@yopmail.com";
            const string Password = "Doe#123456";

            var existingUser = await userManager.FindByEmailAsync(Email);

            if (existingUser == null)
            {
                var user = new User
                {
                    UserName = Email,
                    Email = Email,
                    EmailConfirmed = true,
      
                    PasswordHash = Password
                };
                var result = await userManager.CreateAsync(user, Password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, UserRolesEnum.Customer.ToString());
                }
                else
                {
                    throw new Exception("Failed to create customer user");
                }
            }
        }
        public static async Task SeedProduct(this IApplicationBuilder app)
        {
            var context = app.ApplicationServices.CreateScope().ServiceProvider.GetRequiredService<ChopDbContext>();
            var prodVariation = await context.Products.ToListAsync();       
            if (prodVariation.Count == 0)
            {
                var baseDir = Directory.GetCurrentDirectory();
                var productPath = File.ReadAllText(FilePath(baseDir, "C:\\Users\\hp\\source\\repos\\ChopNowPresentation\\ChopNowInfrastructure\\DataSeed\\Product.json"));
                var products = JsonConvert.DeserializeObject<List<Product>>(productPath);
                foreach (var item in products)
                {
                    var product = new Product()
                    {
                        Id = item.Id,
                        Name = item.Name,
                        InStock = item.InStock,
                        TotalQuantity = item.TotalQuantity,
                        Description = item.Description,
                        ImageUrl = item.ImageUrl,
                        Price = item.Price
                    };

                    await context.Products.AddAsync(product);
                }
                await context.SaveChangesAsync();
            }
        }
        static string FilePath(string folderName, string fileName)
        {
            return Path.Combine(folderName, fileName);
        }
    }
}
