using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Requests
{
    public class ReviewRequest
    {
        public string CourseId { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
    }
}
