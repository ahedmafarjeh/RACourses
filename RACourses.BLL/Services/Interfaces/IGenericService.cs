using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Interfaces
{
    public interface IGenericService<TRequest,TResponse,TEntity>
    {
        Task<TResponse> CreateAsync(TRequest request);
        Task<IEnumerable<TResponse>> GetAllAsync();
        Task<TResponse> GetByIdAsync(int Id);
        Task<int> DeleteAsync(int Id);
        Task<int> UpdateAsync(int Id, TRequest request);

    }
}
