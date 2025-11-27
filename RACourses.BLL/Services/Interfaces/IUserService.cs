using RACourses.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAllAsync();
        Task<UserDTO> GetByIdAsync(String userId);
        public Task<bool> BlockUserAsync(string userId, int days);
        public Task<bool> UnBlockUserAsync(string userId);
        public Task<bool> IsBlockUserAsync(string userId);
        public Task<bool> ChangeUserRole(string userId, string roleName);
    }
}
