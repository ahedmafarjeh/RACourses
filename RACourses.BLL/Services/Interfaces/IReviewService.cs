using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface IReviewService
    {
        Task<int> AddReviewAsync(string studentId, ReviewRequest request);
        Task<List<ReviewResponse>> GetCourseReviewsAsync(string courseId);
        Task<int> DeleteReview(string studentId, string courseId);
        Task<int> UpdateReview(string studentId,ReviewRequest request);

    }
}
