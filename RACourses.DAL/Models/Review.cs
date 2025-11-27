using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Models
{
    [PrimaryKey(nameof(StudentId),nameof(CourseId))]
    public class Review
    {
        public string StudentId { get; set; }
        public ApplicationUser Student { get; set; }
        public string CourseId { get; set; }
        public Course Course { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
