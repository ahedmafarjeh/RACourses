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
    public class LessonRepository:GenericRepository<Lesson>,ILessonRepository
    {
        private readonly ApplicationDbContext context;

        public LessonRepository(ApplicationDbContext context):base(context)
        {
            this.context = context;
        }

       public async Task<List<Lesson>> GetCourseLessonsAsync(string courseId)
        {
            return await context.Lessons.Include(l => l.Course).Where(l => l.CourseId == courseId).ToListAsync();
        }
        public async Task<Lesson> GetLessonAndCourseAsync(int lessonId)
        {
            return await context.Lessons.Include(l => l.Course).FirstOrDefaultAsync(l=> l.Id ==lessonId);
        }
       
    }
}
