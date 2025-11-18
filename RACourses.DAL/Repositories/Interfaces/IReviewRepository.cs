using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<int> AddReviewAsync(Review review);
        Task<bool> ExistsAsync(string studentId, int courseId);
        Task<List<Review>> GetReviewsByCourseAsync(int courseId);
    }
}
