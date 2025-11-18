using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Models
{
    [PrimaryKey(nameof(StudentId), nameof(LessonId))]

    public class StudentLessonProgress
    {
        public string StudentId { get; set; }
        public ApplicationUser Student {  get; set; }
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime? CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
