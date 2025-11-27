using Microsoft.AspNetCore.Http;
using RACourses.DAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminStatsDTO> GetDashboardStatsAsync(int limit, HttpRequest httpRequest);

    }
}
