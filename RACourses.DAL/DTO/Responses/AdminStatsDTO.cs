using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Responses
{
    public class AdminStatsDTO
    {
        public int TotalCourses { get; set; }
        public int TotalUsers { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalStudents { get; set; }
        public double TotalRevenue { get; set; }
        public List<CourseResponse> TopCourses { get; set; }
    }
}
