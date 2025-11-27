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
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
    {
        private readonly ApplicationDbContext context;

        public EnrollmentRepository(ApplicationDbContext context):base(context)
        {
            this.context = context;
        }

        public async Task<Enrollment> GetEnrollmentCourseAsync(string courseId, string userId)
        {
            return await context.Enrollments.Include(e => e.Course).Include(e => e.Student).FirstOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == userId);
        }
        public async Task<List<Course>> GetStudentCoursesAsync(string studentId)
        {
            return await context.Enrollments.Where(e => e.StudentId == studentId).Select(e => e.Course).ToListAsync();
        }
        public async Task<double> GetTotalRevenueAsync()
        {
            return await context.Enrollments.Include(e => e.Course).SumAsync(e=> e.Course.Price);
        }
        //public async Task<Enrollment> GetByPaymentIdAsync(string paymentId)
        //{
        //    return await context.Enrollments
        //        .Include(e => e.Course)
        //        .Include(e => e.Student)
        //        .FirstOrDefaultAsync(e => e.PaymentId == paymentId);
        //}
    }
}
