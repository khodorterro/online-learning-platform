using OnlineLearning.BusinessLayer.Interfaces;
using OnlineLearning.DataAccessLayer.Entities;
using OnlineLearning.DataAccessLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearning.BusinessLayer.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepo;
        private readonly IEnrolledCourseRepository _enrollmentRepo;

        public ReviewService(
            IReviewRepository reviewRepo,
            IEnrolledCourseRepository enrollmentRepo)
        {
            _reviewRepo = reviewRepo;
            _enrollmentRepo = enrollmentRepo;
        }

        public async Task<Review> CreateAsync(int userId, int courseId, int rating, string? comment)
        {

            if (!await _enrollmentRepo.IsUserEnrolledAsync(userId, courseId))
                throw new UnauthorizedAccessException(
                    "You must enroll before reviewing"
                );


            if (await _reviewRepo.ExistsAsync(userId, courseId))
                throw new InvalidOperationException(
                    "You already reviewed this course"
                );

            var review = new Review
            {
                UserId = userId,
                CourseId = courseId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepo.AddAsync(review);
            return review;
        }

        public async  Task<IEnumerable<Review>> GetByCourseIdAsync(int courseId)
        {
            return await _reviewRepo.GetByCourseIdAsync(courseId);
        }
        public async  Task<int> GetNumberOfReviews()
        {
            return await _reviewRepo.GetNumberOfReviews();
        }
        public async Task<IEnumerable<Review>> GetAllReviews()
        {
            return await _reviewRepo.GetAllReviews();
        }
    }

}
