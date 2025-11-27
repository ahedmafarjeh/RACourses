using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Models
{
    [Index(nameof(CourseId), nameof(Order), IsUnique = true)]
    public class Lesson : ICreateUpdateAt
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Video { get; set; }
        public int Order { get; set; }
        public DateTime CreatedAt { get ; set ; }
        public DateTime UpdatedAt { get ; set; }
        public string CourseId { get; set; }
        public Course Course { get; set; }
        
    }
}
