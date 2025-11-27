using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Requests
{
    public class LessonRequest
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public IFormFile Video { get; set; }
        public int Order { get; set; }
        public string CourseId { get; set; }
    }
}
