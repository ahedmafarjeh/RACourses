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
        Task<bool> ExistsAsync(string studentId, string courseId);
        Task<List<Review>> GetReviewsByCourseAsync(string courseId);
        Task<int> DeleteReviewAsync(string studentId, string courseId);
        Task<int> UpdateReviewAsync(Review review);
        Task<Review> GetReviewAsync(string studentId, string courseId);

    }
}
