using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface ICategoryService:IGenericService<CategoryRequest,CategoryResponse,Category>
    {
    }
}
