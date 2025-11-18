using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Requests
{
    public class StudentLessonProgressRequest
    {
        public string StudentId { get; set; }
        public int LessonId { get; set; }
    }
}
