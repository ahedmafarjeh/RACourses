using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface IEnrollmentRepository:IGenericRepository<Enrollment>
    {
       Task<Enrollment> GetEnrollmentCourseAsync(int courseId, string userId);
        Task<List<Course>> GetStudentCoursesAsync(string studentId);
       Task<Enrollment> GetByPaymentIdAsync(string paymentId);

    }
}
