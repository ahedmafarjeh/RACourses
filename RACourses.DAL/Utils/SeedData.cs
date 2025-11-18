using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RACourses.DAL.Data;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Utils
{
    public class SeedData : ISeedData
    {
        private readonly ApplicationDbContext context;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;

        public SeedData(
            ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            this.context = context;
            this.roleManager = roleManager;
            this.userManager = userManager;
        }
        public async Task IdentityDataSeedingAsync()
        {
            if (!await roleManager.Roles.AnyAsync())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("Instructor"));
                await roleManager.CreateAsync(new IdentityRole("Student"));
            }
            if (!await userManager.Users.AnyAsync())
            {
                var user1 = new ApplicationUser()
                {
                    Email = "ahed@gmail.com",
                    FullName = "Ahed Mafarjeh",
                    PhoneNumber = "1234567890",
                    UserName = "ahed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };
                var user2 = new ApplicationUser()
                {
                    Email = "ro'a@gmail.com",
                    FullName = "ro'a roro",
                    PhoneNumber = "1234567890",
                    UserName = "roa",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };
                var user3 = new ApplicationUser()
                {
                    Email = "ahedmafarjeh10@gmail.com",
                    FullName = "ahed m",
                    PhoneNumber = "1234567890",
                    UserName = "ahed mafarjeh",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(user1, "Pass@1212");
                await userManager.CreateAsync(user2, "Pass@1212");
                await userManager.CreateAsync(user3, "Pass@1212");

                await userManager.AddToRoleAsync(user3, "Admin");
                await userManager.AddToRoleAsync(user2, "Instructor");
                await userManager.AddToRoleAsync(user1, "Student");

            }

            await context.SaveChangesAsync();
        }
    }
    }

