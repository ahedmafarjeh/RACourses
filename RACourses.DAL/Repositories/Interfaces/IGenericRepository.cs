using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T>
    {
        Task<int> AddAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int Id);
        Task<T> GetByIdAsync(string Id);
        Task<int> RemoveAsync(T entity);
        Task<int> UpdateAsync(T entity);
    }
}
