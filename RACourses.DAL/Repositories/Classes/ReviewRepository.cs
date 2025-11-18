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
    public class ReviewRepository:IReviewRepository
    {
        private readonly ApplicationDbContext context;

        public ReviewRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<int> AddReviewAsync(Review review)
        {
            context.Reviews.Add(review);
            return await context.SaveChangesAsync();
            
        }

        public async Task<bool> ExistsAsync(string studentId, int courseId)
        {
            return await context.Reviews.AnyAsync(r => r.StudentId == studentId && r.CourseId == courseId);
        }

        public async Task<List<Review>> GetReviewsByCourseAsync(int courseId)
        {
            return await context.Reviews
                .Where(r => r.CourseId == courseId)
                .Include(r => r.Student)
                .ToListAsync();
        }
    }
}
