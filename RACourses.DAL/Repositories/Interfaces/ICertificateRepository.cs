using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface ICertificateRepository
    {
        Task<Certificate> GetByStudentAndCourseAsync(string studentId, string courseId);
        Task AddAsync(Certificate certificate);
    }
}
