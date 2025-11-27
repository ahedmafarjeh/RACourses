using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface IStudentLessonProgressRepository : IGenericRepository<StudentLessonProgress>
    {
       Task<StudentLessonProgress> GetProgressAsync(string studentId, int lessonId);
       Task<int> GetCompletedLessonsAsync(string courseId, string studentId);


    }
}
