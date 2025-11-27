using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAllAsync();
        Task<ApplicationUser> GetByIdAsync(String userId);
        public Task<bool> BlockUserAsync(string userId, int days);
        public Task<bool> UnBlockUserAsync(string userId);
        public Task<bool> IsBlockUserAsync(string userId);
        public Task<bool> ChangeUserRole(string userId, string roleName);
        Task<int> GetTotalUsersAsync();
        Task<int> GetTotalInstructorsAsync();
        Task<int> GetTotalStudentsAsync();

    }
}
