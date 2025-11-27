using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface ILessonRepository:IGenericRepository<Lesson>
    {
       Task<List<Lesson>> GetCourseLessonsAsync(string courseId);
       Task<Lesson> GetLessonAndCourseAsync(int lessonId);
       


    }
}
