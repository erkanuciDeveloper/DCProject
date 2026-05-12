using DCService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Domain.Interfaces
{
    /// <summary>
    /// Interface for all entities
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IRepository<T> where T : Entity, IAggregateRoot
    {
        /// <summary>
        /// Get user by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<T?> GetByIdAysnc(Guid id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Get All Data
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<IReadOnlyList<T>> GetAllAsycn(CancellationToken cancellationToken = default);

        /// <summary>
        /// Add Data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete data
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task DeleteAsync(T entity, CancellationToken cancellationToken = default);


        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);


    }
}
