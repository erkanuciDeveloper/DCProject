using DCService.Domain.Common;
using DCService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Infrastructure.Repositories
{
    /// <summary>
    /// Entitity Freamwork Repository 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class EfRepository<T> : IRepository<T> where T : Entity, IAggregateRoot
    {
        protected readonly DcServiceDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        /// <summary>
        /// Constructure for initilica seting 
        /// </summary>
        protected EfRepository(DcServiceDbContext dbContext)
        {
            _dbContext   = dbContext;
            _dbSet =_dbContext.Set<T>();
        }
        /// <summary>
        ///  Methoted for addeed data as a async
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }
        /// <summary>
        ///  Use for deleting data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual async Task DeleteAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Ckeck if is exist
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AnyAsync(e => e.Id == id, cancellationToken);
        }


        /// <summary>
        /// Gell all as a async
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual async Task<IReadOnlyList<T>> GetAllAsycn(CancellationToken cancellationToken = default)
        {
           return await _dbSet.ToListAsync(cancellationToken);
        }
        /// <summary>
        /// Get data by id as as async
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual async Task<T?> GetByIdAysnc(Guid id, CancellationToken cancellationToken = default)
        {
           return await _dbSet.FirstOrDefaultAsync(e=>e.Id == id, cancellationToken);
        }

        /// <summary>
        /// Update data as as async
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _dbSet.Update(entity);
            await Task.CompletedTask;
        }
    }
}
