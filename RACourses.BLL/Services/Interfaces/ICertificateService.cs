using Microsoft.AspNetCore.Http;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface ICertificateService
    {
        Task<Certificate> GenerateCertificateAsync(string studentId, string studentName, string courseId, HttpRequest request);

    }
}
