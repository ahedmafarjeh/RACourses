using Mapster;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Classes;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository reviewRepository;
        private readonly IEnrollmentRepository enrollmentRepository;
        private readonly ICourseRepository courseRepository;

        public ReviewService(
            IReviewRepository reviewRepository,
            IEnrollmentRepository enrollmentRepository,
            ICourseRepository courseRepository)
        {
            this.reviewRepository = reviewRepository;
            this.enrollmentRepository = enrollmentRepository;
            this.courseRepository = courseRepository;
        }

        public async Task<int> AddReviewAsync(string studentId, ReviewRequest request)
        {
            var enrollment = await enrollmentRepository.GetEnrollmentCourseAsync(request.CourseId, studentId);
            if (enrollment == null || enrollment.Price >= 50.0)
            {
                throw new Exception("The student is either not enrolled in the course or did not watch enough courses");
            }
            if (await reviewRepository.ExistsAsync(studentId, request.CourseId))
            {
                throw new Exception("Student already submitted a review");
            }
            var course = await courseRepository.GetByIdAsync(request.CourseId);
            if (course == null)
            {
                throw new Exception("course not vaild");
            }

            var review = request.Adapt<Review>();
            review.StudentId = studentId;
            return await reviewRepository.AddReviewAsync(review);

        }

        public async Task<List<ReviewResponse>> GetCourseReviewsAsync(string courseId)
        {
            var reviews = await reviewRepository.GetReviewsByCourseAsync(courseId);
            return reviews.Select(r => r.Adapt<ReviewResponse>()).ToList();
        }
        public async Task<int> DeleteReview(string studentId, string courseId)
        {
            return await reviewRepository.DeleteReviewAsync(studentId,courseId);
        }
        public async Task<int> UpdateReview(string studentId,ReviewRequest request)
        {
            var review = await reviewRepository.GetReviewAsync(studentId, request.CourseId);
            if (review == null)
            {
                throw new Exception("This review is not found");
            }

            var updatedReview = request.Adapt(review);
            updatedReview.StudentId = studentId;
            return await reviewRepository.UpdateReviewAsync(updatedReview);
        }

    }
}
