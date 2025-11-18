using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.Data.Migrations;
using RACourses.DAL.DTO.Requests;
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
    public class LessonSerice : GenericService<LessonRequest, LessonResponse, Lesson>, ILessonService
    {
        private readonly ILessonRepository repository;
        private readonly IFileService fileService;
        private readonly ICourseRepository courseRepository;
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly IStudentLessonProgressRepository progressRepository;

        public LessonSerice(
            ILessonRepository repository,
            IFileService fileService,
            ICourseRepository courseRepository,
            IEnrollmentRepository enrollmentRepository,
            IStudentLessonProgressRepository progressRepository) : base(repository)
        {
            this.repository = repository;
            this.fileService = fileService;
            this.courseRepository = courseRepository;
            this.enrollmentRepository = enrollmentRepository;
            this.progressRepository = progressRepository;
        }

        public async Task<int> CreateLessonAsync(LessonRequest request,string userId,string userRole)
        {
            var course = await courseRepository.GetByIdAsync(request.CourseId);
            
            if (userRole == "Instructor" && userId != course.InstructorId)
            {
                throw new Exception("You are not allowed to create lesson in this course");
            }
            var lesson = request.Adapt<Lesson>();
            lesson.CreatedAt = DateTime.Now;
            lesson.UpdatedAt = DateTime.Now;
            if (request.Video != null)
            {
                var videoPath = await fileService.UploadAsync(request.Video);
                lesson.Video = videoPath;
            }

            return await repository.AddAsync(lesson);
        }
        public async Task<List<LessonResponse>> GetAllLessonsAsync(HttpRequest httpRequest)
        {
            var lessons = await repository.GetAllAsync();
            if (lessons == null)
            {
                throw new Exception("There are no lessons");
            }
            return lessons.Select(l => new LessonResponse()
            {
                Id = l.Id,
                Title = l.Title,
                Content = l.Content,
                Order = l.Order,
                Video = $"{httpRequest.Scheme}://{httpRequest.Host}/Images/{l.Video}"
            }).ToList();
        }
        
        public async Task<int> UpdateLessonAsync(HttpRequest httpRequest,int lessonId, LessonRequest request,string userId,string userRole)
        {
            var lesson = await repository.GetLessonAndCourseAsync(lessonId);
            
            if(lesson == null)
            {
                throw new Exception("The lesson not found");
            }
            if (userRole == "Instructor" && userId != lesson.Course.InstructorId)
            {
                throw new Exception("You are not permitted to make changes to this lesson");
            }
            var videoPath = lesson.Video;
            if (request.Video != null)
            {
                videoPath = await fileService.UploadAsync(request.Video);
                
            }
            
            lesson.UpdatedAt = DateTime.UtcNow;
            var updatedLesson = request.Adapt(lesson);
            lesson.Video = videoPath;
            return await repository.UpdateAsync(updatedLesson);
        }
        public async Task<int> DeleteLessonAsync(int lessonId,string userId,string userRole)
        {
            var lesson = await repository.GetLessonAndCourseAsync(lessonId);
            
            if (lesson == null)
            {
                throw new Exception("This lesson not found");
            }
            if(userRole == "Instructor" && userRole != lesson.Course.InstructorId)
            {
                throw new Exception("You can't delete this lesson");
            }

            return await repository.RemoveAsync(lesson);
            
        }

        public async Task<bool> MarkLessonCompleted(int lessonId, string studentId)
        {
            var lesson = await repository.GetLessonAndCourseAsync(lessonId);
            var enrollment = await enrollmentRepository.GetEnrollmentCourseAsync(lesson.Course.Id,studentId);
            if (enrollment == null)
            {
                throw new Exception("This student is not enrolled in this course");
            }
            var progress = await progressRepository.GetProgressAsync(studentId, lessonId);
            if(progress == null)
            {
                var studentProgress = new StudentLessonProgress
                {
                    StudentId = studentId,
                    LessonId = lessonId,
                    IsCompleted = true
                };
                await progressRepository.AddAsync(studentProgress);

                return true;
            }
            else
            {
                return false;
            }
        }

        
    }
}
