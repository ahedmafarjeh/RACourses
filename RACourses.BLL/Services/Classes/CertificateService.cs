using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using QuestPDF.Fluent;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class CertificateService:ICertificateService
    {
        private readonly ICertificateRepository repository;
        private readonly IWebHostEnvironment env;
        private readonly ICourseRepository courseRepository;
        private readonly IEnrollmentRepository enrollmentRepository;

        public CertificateService(
            ICertificateRepository repository,
            IWebHostEnvironment env,
            ICourseRepository courseRepository,
            IEnrollmentRepository enrollmentRepository)
        {
            this.repository = repository;
            this.env = env;
            this.courseRepository = courseRepository;
            this.enrollmentRepository = enrollmentRepository;
        }

        public async Task<Certificate> GenerateCertificateAsync(string studentId, string studentName, int courseId,HttpRequest request)
        {
            var enrollment = await enrollmentRepository.GetEnrollmentCourseAsync(courseId,studentId);
            if (enrollment == null || enrollment .Progress != 100.0)
            {
                throw new Exception("This student is not enrolled in this course or student did not complete the course ");
            }
            var course = await courseRepository.GetByIdAsync(courseId);
            var existing = await repository.GetByStudentAndCourseAsync(studentId, courseId);
            if (existing != null) return existing;

           
            string folderPath = Path.Combine(env.WebRootPath, "certificates");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid()}.pdf";
            string filePath = Path.Combine(folderPath, fileName);

            var document = new CertificateDocument(studentName, course.Title, DateTime.UtcNow);
            document.GeneratePdf(filePath);

           
            var certificate = new Certificate
            {
                StudentId = studentId,
                CourseId = courseId,
                IsuuedAt = DateTime.UtcNow,
                CertificateUrl = $"{request.Scheme}://{request.Host}/certificates/{fileName}"
            };

            await repository.AddAsync(certificate);

            return certificate;
        }

    }
}
