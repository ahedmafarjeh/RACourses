using Microsoft.AspNetCore.Http;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface ICourseService 
    {
        Task<int> CreateCourseAsync(CourseRequest request, string UserId);
        //Task<List<CourseResponse>> GetAllCourcesAsync(HttpRequest httpRequest,int? CourseId, string? instructorId, string userId, string userRole);
        Task<List<CourseResponse>> GetInstructorCoursesAsync(string instructorId, HttpRequest httpRequest);
        Task<object> GetPublishedCoursesAsync(HttpRequest httpRequest);
        Task<List<CourseResponse>> GetAllCoursesAsync(HttpRequest httpRequest);
        Task<CourseResponse> GetCourseAsync(HttpRequest httpRequest, string courseId);
        Task<int> RemoveCourseAsync(string Id, string UserId, string userRole);
        Task<int> UpdateCourseAsync(string Id, CourseRequest request, HttpRequest httpRequest, string? instructorId, string userRole);
        Task<double> GetCourseProgress(string courseId, string studentId);
        Task<List<LessonResponse>> GetCourseLessonsAsync(HttpRequest httpRequest, string courseId, string userId, string userRole);
        Task<bool> MakeCoursePublishedAsync(string courseId);
        Task<bool> CheckCourseIsPublished(string courseId);
        Task<object> GetStudentCourses(string studentId, HttpRequest httpRequest);



    }
}
