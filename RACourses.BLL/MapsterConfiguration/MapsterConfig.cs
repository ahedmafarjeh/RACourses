using Mapster;
using Microsoft.Extensions.DependencyInjection;
using RACourses.DAL.DTO.Responses;
using RACourses.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.MapsterConfiguration
{
    public static class MapsterConfig
    {
        public static void MapsterConfigReview(this IServiceCollection services)
        {
            TypeAdapterConfig<Review,ReviewResponse>
                .NewConfig()
                .Map(rr=>rr.FullName , r=>r.Student.FullName).TwoWays();
                
        }
    }
}
