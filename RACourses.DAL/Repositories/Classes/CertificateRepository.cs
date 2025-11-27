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
    public class CertificateRepository: ICertificateRepository
    {
        private readonly ApplicationDbContext context;

        public CertificateRepository(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<Certificate> GetByStudentAndCourseAsync(string studentId, string courseId)
        {
            return await context.Certificates.FirstOrDefaultAsync(c => c.StudentId == studentId && c.CourseId == courseId);
        }

        public async Task AddAsync(Certificate certificate)
        {
            context.Certificates.Add(certificate);
            await context.SaveChangesAsync();
        }
    }
}
