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
    public interface ILessonService:IGenericService<LessonRequest,LessonResponse,Lesson>
    {
       Task<int> CreateLessonAsync(LessonRequest request, string userId, string userRole);
       Task<List<LessonResponse>> GetAllLessonsAsync(HttpRequest httpRequest);
       Task<int> UpdateLessonAsync(HttpRequest httpRequest, int lessonId, LessonRequest request, string userId, string userRole);
       Task<int> DeleteLessonAsync(int lessonId, string userId, string userRole);
       Task<bool> MarkLessonCompleted(int lessonId, string studentId);
        



    }
}
