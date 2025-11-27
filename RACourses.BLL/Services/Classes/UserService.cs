using Mapster;
using Microsoft.AspNetCore.Identity;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class UserService: IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly UserManager<ApplicationUser> userManager;

        public UserService(IUserRepository userRepository,UserManager<ApplicationUser> userManager)
        {
            this.userRepository = userRepository;
            this.userManager = userManager;
        }
        public async Task<bool> BlockUserAsync(string userId, int days)
        {
            return await userRepository.BlockUserAsync(userId, days);
        }

        public async Task<List<UserDTO>> GetAllAsync()
        {
            var users = await userRepository.GetAllAsync();
            var userDTOs = new List<UserDTO>();
            foreach (var user in users)
            {
                var role = await userManager.GetRolesAsync(user);
                userDTOs.Add(new UserDTO
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    UserName = user.UserName,
                    PhoneNumber = user.PhoneNumber,
                    EmailConfirmed = user.EmailConfirmed,
                    Email = user.Email,
                    RoleName = role.FirstOrDefault()
                });
            }
            return userDTOs;
        }

        public async Task<UserDTO> GetByIdAsync(string userId)
        {
            var user = await userRepository.GetByIdAsync(userId);
            return user.Adapt<UserDTO>();
        }

        public async Task<bool> IsBlockUserAsync(string userId)
        {
            return await userRepository.IsBlockUserAsync(userId);
        }

        public async Task<bool> UnBlockUserAsync(string userId)
        {
            return await userRepository.UnBlockUserAsync(userId);
        }
        public async Task<bool> ChangeUserRole(string userId, string roleName)
        {
            return await userRepository.ChangeUserRole(userId, roleName);

        }

    }
}
