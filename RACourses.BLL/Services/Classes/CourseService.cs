using Azure.Core;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.Data.Migrations;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Classes;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository repository;
        private readonly IFileService fileService;
        private readonly ILessonRepository lessonRepository;
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly IStudentLessonProgressRepository progressRepository;

        public CourseService(
            ICourseRepository repository,
            IFileService fileService,
            ILessonRepository lessonRepository,
            IEnrollmentRepository enrollmentRepository,
            IStudentLessonProgressRepository progressRepository)
        {
            this.repository = repository;
            this.fileService = fileService;
            this.lessonRepository = lessonRepository;
            this.enrollmentRepository = enrollmentRepository;
            this.progressRepository = progressRepository;
        }

        public async Task<int> CreateCourseAsync(CourseRequest request, string UserId)
        {
            var course = request.Adapt<Course>();
            course.InstructorId = UserId;
            course.CreatedAt = DateTime.Now;
            course.UpdatedAt = DateTime.Now;
            if (request.ThumbnailImage != null)
            {
                var imagePath = await fileService.UploadAsync(request.ThumbnailImage);
                course.ThumbnailImage = imagePath;
            }

            return await repository.AddAsync(course);
        }

        public async Task<CourseResponse> GetCourseAsync(HttpRequest httpRequest, string courseId)
        {
            var course = await repository.GetByIdAsync(courseId);
            if (course == null)
            {
                throw new Exception("Course not found");
            }
            return new CourseResponse()
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                IsPublished = course.IsPublished,
                ThumbnailImageUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{course.ThumbnailImage}"
            };
        }
        public async Task<List<CourseResponse>> GetAllCoursesAsync(HttpRequest httpRequest)
        {
            var courses = await repository.GetAllAsync();
            if (courses == null)
            {
                throw new Exception("There are no courses");
            }
            return courses.Select(c => new CourseResponse()
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,
                IsPublished = c.IsPublished,
                ThumbnailImageUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{c.ThumbnailImage}"
            }).ToList();
        }

        public async Task<List<CourseResponse>> GetInstructorCoursesAsync(string instructorId, HttpRequest httpRequest)
        {
            var courses = await repository.GetInstructorCoursesAsync(instructorId);
            if (courses == null)
            {
                throw new Exception("There are no courses for this instructor");
            }
            return courses.Select(c => new CourseResponse()
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Price = c.Price,

                ThumbnailImageUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{c.ThumbnailImage}"
            }).ToList();

        }
        public async Task<object> GetPublishedCoursesAsync(HttpRequest httpRequest)
        {
            var allCourses = await repository.GetAllAsync();
            var publishedCourses = allCourses.Where(c => c.IsPublished);
            if (publishedCourses == null)
            {
                throw new Exception("There are no published courses");
            }
            return publishedCourses.Select(c => new
            {
                c.Id,
                c.Title,
                c.Description,
                c.Price,
                ThumbnailUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{c.ThumbnailImage}"
            }).ToList();
        }
        //public  async Task<List<CourseResponse>> GetAllCourcesAsync(HttpRequest httpRequest,int? CourseId,string? instructorId,string userId,string userRole)
        //{
        //    if (userRole == null)
        //    {
        //        userRole = "Guest";
        //    }
        //    //var courses = await repository.GetAllAsync();
        //    List<Course> courses = [];
        //    if (CourseId.HasValue)
        //    {
        //        var course = await repository.GetByIdAsync(CourseId.Value);
        //        if (course == null)
        //        {
        //            return new List<CourseResponse>();

        //        }
        //        courses.Add(course!);
        //    }
        //    if (!string.IsNullOrEmpty(instructorId) && (userRole == "Admin" || userRole == "Instructor"))
        //    {
        //        if (userRole == "Instructor")
        //        {
        //            instructorId = userId;
        //        }
        //        courses = await repository.GetInstructorCoursesAsync(instructorId!);
        //    }
        //    else
        //    {
        //       if (userRole == "Student" || userRole == "Guest")
        //        {
        //            var allCourses = await repository.GetAllAsync();
        //            var publishedCourses = allCourses.Where(c => c.IsPublished);
        //            courses.AddRange(publishedCourses);
        //        }
        //    }


        //    return  courses.Select(c => new CourseResponse()
        //    {
        //        Id = c.Id,
        //        Title = c.Title,
        //        Description = c.Description,
        //        Price = c.Price,
        //        ThumbnailImageUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{c.ThumbnailImage}"
        //    }).ToList();

        //}

        public async Task<int> RemoveCourseAsync(string Id, string UserId, string userRole)
        {

            var course = await repository.GetByIdAsync(Id);
            if (course == null)
            {
                return 0;
            }
            if (userRole == "Instructor" && UserId != course.InstructorId)
            {
                return -1;
            }
            return await repository.RemoveAsync(course);
        }

        public async Task<int> UpdateCourseAsync(string Id, CourseRequest request, HttpRequest httpRequest, string? instructorId, string userRole)
        {

            var course = await repository.GetByIdAsync(Id);
            if (course == null)
            {
                return 0;
            }
            if (userRole == "Instructor" && course.InstructorId != instructorId)
            {
                throw new Exception("You can't update this course");
            }

            var imagePath = course.ThumbnailImage;
            if (request.ThumbnailImage != null)
            {
                imagePath = await fileService.UploadAsync(request.ThumbnailImage);
                //course.ThumbnailImage = imagePath;
            }
            course.UpdatedAt = DateTime.UtcNow;
            var updatedCourse = request.Adapt(course);
            updatedCourse.ThumbnailImage = imagePath;
            return await repository.UpdateAsync(updatedCourse);
        }

        public async Task<double> GetCourseProgress(string courseId, string studentId)
        {
            var allCourseLessons = await lessonRepository.GetCourseLessonsAsync(courseId);
            if (allCourseLessons == null || allCourseLessons.Count() == 0)
            {
                throw new Exception("There are no lessons for this course");
            }
            var totalCourseLessons = allCourseLessons.Count();
            var completedLesson = await progressRepository.GetCompletedLessonsAsync(courseId, studentId);
            if (completedLesson == null || completedLesson == 0)
            {
                throw new Exception("There are no complitaed lessons");
            }
            double courseProgress = (double)completedLesson / totalCourseLessons * 100;
            var enrollment = await enrollmentRepository.GetEnrollmentCourseAsync(courseId, studentId);
            if (enrollment != null)
            {
                enrollment.Progress = courseProgress;
                await enrollmentRepository.UpdateAsync(enrollment);
            }
            else
            {
                throw new Exception("The student has not enrolled in this course");
            }
            return courseProgress;
        }

        public async Task<List<LessonResponse>> GetCourseLessonsAsync(HttpRequest httpRequest, string courseId, string userId, string userRole)
        {
            var courseLessons = await lessonRepository.GetCourseLessonsAsync(courseId);
            var course = await repository.GetByIdAsync(courseId);
            if (courseLessons == null || courseLessons.Count == 0)
            {
                throw new Exception("This course doesn’t contain any materials or Course not found");
            }
            if (userRole == "Instructor" && userId != course.InstructorId)
            {
                throw new Exception("You are not permitted to see this course lessons");
            }
            if (userRole == "Student")
            {
                var enrollment = await enrollmentRepository.GetEnrollmentCourseAsync(courseId, userId);
                if (enrollment == null || enrollment.IsPaid == false)
                {
                    throw new Exception("The student is either not enrolled in the course or is enrolled but hasn’t paid");
                }
            }
            return courseLessons.Select(l => new LessonResponse()
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                Order = l.Order,
                Video = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{l.Video}"
            }).ToList();

        }

        public async Task<bool> MakeCoursePublishedAsync(string courseId)
        {
            var course = await repository.GetByIdAsync(courseId);
            if (course == null)
            {
                throw new Exception("Course not found");
            }
            if (course.IsPublished)
            {
                return false;
            }
            course.IsPublished = true;
            await repository.UpdateAsync(course);
            return true;
        }

       public async Task<bool> CheckCourseIsPublished(string courseId)
        {

            var course = await repository.GetByIdAsync(courseId);
            if (course == null)
            {
                throw new Exception("Course not found");
            }
            if (course.IsPublished)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

       public async Task<object> GetStudentCourses(string studentId, HttpRequest httpRequest)
        {
            var studentCourses = await enrollmentRepository.GetStudentCoursesAsync(studentId);
            if (studentCourses == null)
            {
                throw new Exception("Student have no courses");
            }

            return studentCourses.Select(c => new
            {
                c.Id,
                c.Title,
                c.Description,
                c.Price,
                ThumbnailUrl = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{c.ThumbnailImage}"
            }).ToList();
        }
    }
}
