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
    public static class CertificateIdGenerator
    {
        public static string Generate()
        {
            var year = DateTime.UtcNow.Year;
            var random = new Random();
            var number = random.Next(100000, 999999);

            return $"CERT-{year}-{number}";
        }
    }
    public class CertificateService : ICertificateService
    {
        private readonly ICertificateRepository _certificateRepo;
        private readonly ICourseProgressService _progressService;

        public CertificateService(
            ICertificateRepository certificateRepo,
            ICourseProgressService progressService)
        {
            _certificateRepo = certificateRepo;
            _progressService = progressService;
        }


        public async Task<Certificate> GenerateAsync(int userId, int courseId)
        {

            var existing = await _certificateRepo.GetByUserAndCourseAsync(userId, courseId);

            if (existing != null)
                return existing;


            int progress = await _progressService.GetCourseProgressAsync(userId, courseId);

            if (progress < 100)
                throw new InvalidOperationException(
                    "Course not completed yet"
                );

            var certificate = new Certificate
            {
                UserId = userId,
                CourseId = courseId,
                GeneratedAt = DateTime.UtcNow,
                CertificateId=CertificateIdGenerator.Generate()

            };

            await _certificateRepo.AddAsync(certificate);
            return certificate;
        }

        public Task<Certificate?> GetByUserAndCourseAsync(int userId, int courseId)
        {
           return _certificateRepo.GetByUserAndCourseAsync(userId, courseId);
        }

        public Task<IEnumerable<Certificate>> GetUserCertificatesAsync(int userId)
        {
            return _certificateRepo.GetByUserIdAsync(userId);
        }

    }
}
