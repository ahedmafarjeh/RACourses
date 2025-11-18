using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.IdentityModel.Tokens;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace RACourses.BLL.Services.Classes
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IEmailSender emailSender;
        private readonly IFileService fileService;
        private readonly IConfiguration configuration;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IFileService fileService,
            IConfiguration configuration,
            SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.emailSender = emailSender;
            this.fileService = fileService;
            this.configuration = configuration;
            this.signInManager = signInManager;
        }
        public async Task<UserResponse> RegisterAsync(RegisterRequest registerRequest, HttpRequest request)
        {

            var user = new ApplicationUser()
            {
                UserName = registerRequest.UserName,
                FullName = registerRequest.FullName,
                PhoneNumber = registerRequest.PhoneNumber,
                Email = registerRequest.Email,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,

            };
            if (registerRequest.ProfileImage is not null)
            {
                var imagePath = await fileService.UploadAsync(registerRequest.ProfileImage);
                user.ProfileImage = imagePath;
            }
            var Result = await userManager.CreateAsync(user, registerRequest.Password);
            if (Result.Succeeded)
            {
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var escapeToken = Uri.EscapeDataString(token); // عشان افهمه هاي التوكن مش عبارة عن مجلد
                var emailURL = $"{request.Scheme}://{request.Host}/api/Identity/Acount/ConfirmEmail?token={escapeToken}&userId={user.Id}";

                await userManager.AddToRoleAsync(user, registerRequest.Role);

                await emailSender.SendEmailAsync(user.Email, "Wellcome", $"<h1>Hello {user.UserName}</h1>" +
                    $"<a href='{emailURL}'>Confirm</a>");
                return new UserResponse
                {
                    Token = registerRequest.Email
                };
            }
            else
            {
                var errors = string.Join("; ", Result.Errors.Select(e => e.Description));
                throw new Exception(errors);
                //throw new Exception($"{Result.Errors}");
            }
        }
        public async Task<string> ConfirmEmail(string token, string userId)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                throw new Exception("user not found");
            }
            var result = await userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return "Email confirmed Sucessfully";
            }
            return "email confirmation failed";
        }

        public async Task<UserResponse> LoginAsync(LoginRequest loginRequest)
        {
            var user = await userManager.FindByEmailAsync(loginRequest.Email);
            if (user is null)
            {
                throw new Exception("Invalid Email or Password");
            }
            var resutl = await signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);
            if (resutl.Succeeded)
            {
                return new UserResponse
                {
                    Token = await CreateTokenAsync(user)
                };
            }
            else if (resutl.IsLockedOut)
            {
                throw new Exception("your account is locked");
            }
            else if (resutl.IsNotAllowed)
            {
                throw new Exception("please confirm your email");
            }
            else
            {
                throw new Exception("Invalid Email or Password");
            }
        }


        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Email,user.Email!),
                    new Claim(ClaimTypes.Name,user.UserName!),
                    new Claim(ClaimTypes.NameIdentifier,user.Id)
                 };
            var Roles = await userManager.GetRolesAsync(user);
            foreach (var role in Roles)
            {

                Claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetSection("jwtOptions")["SecretKey"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: Claims,
                expires: DateTime.Now.AddDays(15),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public async Task<bool> ForgetPasswordAsync(ForgetPasswordRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                throw new Exception("user not found");
            }

            var random = new Random();
            var code = random.Next(1000, 9999).ToString();
            user.CodeResetPassword = code;
            user.PasswordResetExpired = DateTime.UtcNow.AddMinutes(15);
            await userManager.UpdateAsync(user);
            await emailSender.SendEmailAsync(request.Email, "Reset Password", $"<p>code is {code}</p>");
            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                throw new Exception("user not found");
            }
            if (user.CodeResetPassword != request.Code)
            {
                return false;
            }
            if (user.PasswordResetExpired < DateTime.UtcNow)
            {
                return false;
            }
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, token, request.NewPassword);
            if (result.Succeeded)
            {
                await emailSender.SendEmailAsync(request.Email, "change password", "<h1>your password is changed</h1>");

            }
            else
            {
                throw new Exception(result.Errors.ToString());
            }
            return true;

        }
    }
}
