using Microsoft.EntityFrameworkCore;
using RACourses.DAL.Data;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Classes
{
    public class StudentLessonProgressRepository:GenericRepository<StudentLessonProgress>,IStudentLessonProgressRepository
    {
        private readonly ApplicationDbContext context;

        public StudentLessonProgressRepository(ApplicationDbContext context):base(context)
        {
            this.context = context;
        }
        
        public async Task<StudentLessonProgress> GetProgressAsync(string studentId, int lessonId)
        {
            return await context.StudentLessonProgresses.FirstOrDefaultAsync(p => p.StudentId == studentId && p.LessonId == lessonId);
        }

        public async Task<int> GetCompletedLessonsAsync(string courseId, string studentId)
        {
            return await context.StudentLessonProgresses.CountAsync(
                p => p.StudentId == studentId && p.Lesson.CourseId == courseId && p.IsCompleted == true
                );
        }

    }
}
