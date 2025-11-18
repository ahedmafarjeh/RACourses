using Azure.Core;
using Mapster;
using RACourses.BLL.Services.Interfaces;
using RACourses.DAL.Models;
using RACourses.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class GenericService<TRequest, TResponse, TEntity> : IGenericService<TRequest, TResponse, TEntity>
    {
        private readonly IGenericRepository<TEntity> repository;

        public GenericService(IGenericRepository<TEntity> repository)
        {
            this.repository = repository;
        }
        public async Task<TResponse> CreateAsync(TRequest request)
        {
            var Entity = request.Adapt<TEntity>();
            if(Entity is ICreateUpdateAt EntityWithCreatedUpdated)
            {
                EntityWithCreatedUpdated.CreatedAt = DateTime.UtcNow;
                EntityWithCreatedUpdated.UpdatedAt = DateTime.UtcNow;
            }

            var result = await repository.AddAsync(Entity);
            return result > 0 ? Entity.Adapt<TResponse>() : default  ;

        }

        public async Task<int> DeleteAsync(int Id)
        {
            var Entity = await repository.GetByIdAsync(Id);
            if(Entity == null)
            {
                return 0;
            }
            return await repository.RemoveAsync(Entity);
        }

        public async Task<IEnumerable<TResponse>> GetAllAsync()
        {
            var Entities = await repository.GetAllAsync();
            return Entities.Adapt<IEnumerable<TResponse>>();
        }

        public async Task<TResponse> GetByIdAsync(int Id)
        {
            var Entity = await repository.GetByIdAsync(Id);
            if(Entity == null)
            {
                return default;
            }
            return Entity.Adapt<TResponse>();
        }

        public async Task<int> UpdateAsync(int Id, TRequest request)
        {
            var EntityToUpdate = await repository.GetByIdAsync(Id);
            if(EntityToUpdate == null)
            {
                return 0;
            }
            var UpdatedEntity = request.Adapt(EntityToUpdate);
            if (UpdatedEntity is ICreateUpdateAt EntityWithCreatedUpdated)
            {
                EntityWithCreatedUpdated.UpdatedAt = DateTime.UtcNow;
            }
            return await repository.UpdateAsync(UpdatedEntity);
        }
    }
}
