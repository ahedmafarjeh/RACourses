using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Models
{
    [PrimaryKey(nameof(StudentId), nameof(CourseId))]
    public class Enrollment
    {
        public string StudentId { get; set; }
        public ApplicationUser Student { get; set; }
        public string CourseId { get; set; }
        public Course Course { get; set; }
        public double Price { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public bool IsPaid { get; set; } = false;
        public double Progress { get; set; } = 0.0;
        public string? PaymentId { get; set; }
       
    }
}
