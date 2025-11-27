using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Models
{
    [PrimaryKey(nameof(StudentId), nameof(CourseId))]
    public class Certificate
    {
        public string StudentId { get; set; }
        public ApplicationUser Student { get; set; }
        public string CourseId { get; set; }
        public Course Course { get; set; }
        public DateTime IsuuedAt { get; set; } = DateTime.UtcNow;
        public string CertificateUrl { get; set; }
    }
}
