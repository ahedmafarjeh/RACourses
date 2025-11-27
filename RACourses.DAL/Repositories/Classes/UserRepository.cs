using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Classes
{
    public class UserRepository:IUserRepository
    {
        private readonly UserManager<ApplicationUser> userManager;

        public UserRepository(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<List<ApplicationUser>> GetAllAsync()
        {
            return await userManager.Users.ToListAsync();
        }
        public async Task<int> GetTotalUsersAsync()
        {
            return await userManager.Users.CountAsync();
        }
        public async Task<int> GetTotalInstructorsAsync()
        {
            var users = await userManager.GetUsersInRoleAsync("Instructor");
            return users.Count();
        }
        public async Task<int> GetTotalStudentsAsync()
        {
            var users = await userManager.GetUsersInRoleAsync("Student");
            return users.Count();
        }

        public async Task<ApplicationUser> GetByIdAsync(string userId)
        {
            return await userManager.FindByIdAsync(userId);
        }
        public async Task<bool> BlockUserAsync(string userId, int days)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return false;
            user.LockoutEnd = DateTime.UtcNow.AddDays(days);
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }
        public async Task<bool> UnBlockUserAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return false;
            user.LockoutEnd = null;
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded;
        }
        public async Task<bool> IsBlockUserAsync(string userId)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user is null) return false;
            return user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow;
        }

        public async Task<bool> ChangeUserRole(string userId, string roleName)
        {

            var user = await userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var currentRoles = await userManager.GetRolesAsync(user);
            var reomveRoles = await userManager.RemoveFromRolesAsync(user, currentRoles);
            var addResult = await userManager.AddToRoleAsync(user, roleName);
            return addResult.Succeeded;
        }
    }
}
