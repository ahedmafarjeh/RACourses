using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<List<Course>> GetInstructorCoursesAsync(string instructorId);
        Task<List<Course>> GetTopSellingCoursesAsync(int limit);
        Task<int> GetTotalCoursesAsync();

    }
}
