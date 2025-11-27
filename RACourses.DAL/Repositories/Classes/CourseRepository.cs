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
    public class CourseRepository : GenericRepository<Course>,ICourseRepository
    {
        private readonly ApplicationDbContext context;

        public CourseRepository(ApplicationDbContext context):base(context) 
        {
            this.context = context;
        }
        public async Task<int> GetTotalCoursesAsync()
        {
            return await context.Courses.CountAsync();
        }
        public async Task<List<Course>> GetInstructorCoursesAsync(string instructorId)
        {
            return await context.Courses.Where(c => c.InstructorId == instructorId).Include(c => c.Instructor).ToListAsync();
        }

        public async Task<List<Course>> GetTopSellingCoursesAsync(int limit)
        {
           return await context.Courses.Include(c=> c.Enrollments).Where(c=> c.Enrollments.Any()).OrderByDescending(c => c.Enrollments.Count()).Take(limit).ToListAsync();
        }
    }
}
