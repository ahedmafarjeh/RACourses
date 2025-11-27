using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository userRepository;
        private readonly ICourseRepository courseRepository;
        private readonly IEnrollmentRepository enrollmentRepository;

        public AdminService(
            IUserRepository userRepository,
            ICourseRepository courseRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            this.userRepository = userRepository;
            this.courseRepository = courseRepository;
            this.enrollmentRepository = enrollmentRepository;
        }
        public async Task<AdminStatsDTO> GetDashboardStatsAsync(int limit, HttpRequest httpRequest)
        {
            var topCourses = await courseRepository.GetTopSellingCoursesAsync(limit);
            var topCoursesResponse = topCourses.Select(course=>new CourseResponse()
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                IsPublished = course.IsPublished,
                ThumbnailImageUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{course.ThumbnailImage}"
            }).ToList();

            return new AdminStatsDTO
            {
                TotalCourses = await courseRepository.GetTotalCoursesAsync(),
                TotalUsers = await userRepository.GetTotalUsersAsync(),
                TotalInstructors = await userRepository.GetTotalInstructorsAsync(),
                TotalStudents = await userRepository.GetTotalStudentsAsync(),
                TotalRevenue = await enrollmentRepository.GetTotalRevenueAsync(),
                TopCourses = topCoursesResponse
            };
        }
    }
}
