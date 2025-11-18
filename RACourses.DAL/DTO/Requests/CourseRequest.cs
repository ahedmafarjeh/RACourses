using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Requests
{
    public class CourseRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public IFormFile? ThumbnailImage { get; set; }
        public int CategoryId { get; set; }
    }
}
