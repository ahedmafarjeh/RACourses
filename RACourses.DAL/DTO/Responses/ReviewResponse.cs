using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.DTO.Responses
{
    public class ReviewResponse
    {
        public string? Comment { get; set; }
        public int Rating { get; set; }
        public string FullName { get; set; }
    }
}
