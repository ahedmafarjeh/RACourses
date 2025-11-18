using Microsoft.AspNetCore.Http;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponse> LoginAsync(LoginRequest loginRequest);
        Task<UserResponse> RegisterAsync(RegisterRequest registerRequest, HttpRequest request);
        Task<string> ConfirmEmail(string token, string userId);
        Task<bool> ForgetPasswordAsync(ForgetPasswordRequest request);
        Task<bool> ResetPasswordAsync(ResetPasswordRequest request);

    }
}
