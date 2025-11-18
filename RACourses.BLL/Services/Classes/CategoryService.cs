using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.DTO.Requests;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class CategoryService:GenericService<CategoryRequest,CategoryResponse,Category>,ICategoryService
    {
        public CategoryService(ICategoryRepository repository):base(repository)
        {

        }

    }
}
